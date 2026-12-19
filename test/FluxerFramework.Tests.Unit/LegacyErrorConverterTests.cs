using System;
using System.IO;
using FluxerFramework.API;
using FluxerFramework.Net.Converters;
using Newtonsoft.Json;
using Xunit;

namespace FluxerFramework.Tests;

public sealed class LegacyErrorConverterTests
{
    [Fact]
    public void NumericCodeAndNestedFieldPathsAreReadWithoutModelReflection()
    {
        var error = Parse("""
            {"code":50035,"message":"Invalid request","errors":{
              "_errors":[{"code":"ROOT","message":"root failure"}],
              "embeds":{"0":{"title":{"_errors":[{"code":"TOO_LONG","message":"title failure"}]}}},
              "name":{"_errors":[{"code":"REQUIRED","message":"missing"}]}}}
            """);
        Assert.Equal((DiscordErrorCode)50035, error.Code);
        Assert.Null(error.FluxerCode);
        Assert.Equal("Invalid request", error.Message);
        Assert.Equal(3, error.Errors.Value.Length);
        Assert.False(error.Errors.Value[0].Name.IsSpecified);
        Assert.Equal("ROOT", Assert.Single(error.Errors.Value[0].Errors).Code);
        Assert.Equal("Embeds[0].Title", error.Errors.Value[1].Name.Value);
        Assert.Equal("title failure", Assert.Single(error.Errors.Value[1].Errors).Message);
        Assert.Equal("Name", error.Errors.Value[2].Name.Value);
    }

    [Fact]
    public void FlatFluxerErrorsPreserveNullAndMissingDetails()
    {
        var error = Parse("""
            {"code":"INVALID_FORM_BODY","message":null,"errors":[
                {"path":"name","code":"REQUIRED","message":null},
                {"code":"INVALID","message":"invalid"}]}
            """);
        Assert.Equal("INVALID_FORM_BODY", error.FluxerCode);
        Assert.Equal(default, error.Code);
        Assert.Null(error.Message);
        Assert.Equal(2, error.Errors.Value.Length);
        Assert.Equal("name", error.Errors.Value[0].Name.Value);
        Assert.Null(Assert.Single(error.Errors.Value[0].Errors).Message);
        Assert.Equal("root", error.Errors.Value[1].Name.Value);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"message":null,"errors":null}""")]
    public void AbsentOrNullErrorsRemainUnspecified(string json)
    {
        var error = Parse(json);
        Assert.False(error.Errors.IsSpecified);
        Assert.Equal(default, error.Code);
        Assert.Null(error.Message);
        Assert.Null(error.FluxerCode);
    }

    [Fact]
    public void NestedNullArrayAndEntriesRetainTheirPositions()
    {
        var error = Parse("""{"errors":{"name":{"_errors":null},"value":{"_errors":[null,{"code":null,"message":null}]}}}""");
        Assert.Equal("Name", error.Errors.Value[0].Name.Value);
        Assert.Null(error.Errors.Value[0].Errors);
        Assert.Equal(2, error.Errors.Value[1].Errors.Length);
        Assert.Null(error.Errors.Value[1].Errors[0]);
        Assert.Null(error.Errors.Value[1].Errors[1].Code);
        Assert.Null(error.Errors.Value[1].Errors[1].Message);
    }

    [Fact]
    public void KnownPropertiesRemainCaseInsensitiveAndUnknownCodesRemainNumeric()
    {
        var error = Parse("""{"CODE":123456789,"MESSAGE":"unknown code","ERRORS":{"name":{"_errors":[{"CODE":"INVALID","MESSAGE":"invalid"}]}}}""");
        Assert.Equal((DiscordErrorCode)123456789, error.Code);
        Assert.Equal("unknown code", error.Message);
        Assert.Equal("INVALID", Assert.Single(Assert.Single(error.Errors.Value).Errors).Code);
    }

    [Fact]
    public void ExplicitFluxerCodeStateAndMissingMemberPolicyArePreserved()
    {
        Assert.Null(Parse("""{"code":"UNKNOWN","FluxerCode":null}""").FluxerCode);
        Assert.Equal("explicit", Parse("""{"code":50013,"FluxerCode":"explicit"}""").FluxerCode);
        Assert.Equal("error", Parse("""{"message":"error","future":{"key":1}}""").Message);
        Assert.Throws<JsonSerializationException>(() => Parse("""{"future":1}""", MissingMemberHandling.Error));
    }

    [Fact]
    public void PrimitiveErrorStringsKeepLegacyConversions()
    {
        var error = Parse("""{"message":123,"errors":[{"path":42,"code":100,"message":false}]}""");
        Assert.Equal("123", error.Message);
        var detail = Assert.Single(error.Errors.Value);
        Assert.Equal("42", detail.Name.Value);
        Assert.Equal("100", Assert.Single(detail.Errors).Code);
        Assert.Equal("False", Assert.Single(detail.Errors).Message);
    }

    [Fact]
    public void NullValueIgnorePolicyKeepsExistingCodeState()
    {
        var error = Parse("""{"code":null,"message":"error"}""", nullValueHandling: NullValueHandling.Ignore);
        Assert.Equal(default, error.Code);
        Assert.Equal("error", error.Message);
        var fluxer = Parse("""{"code":"INVALID_FORM_BODY","FluxerCode":null}""", nullValueHandling: NullValueHandling.Ignore);
        Assert.Equal("INVALID_FORM_BODY", fluxer.FluxerCode);
    }

    [Theory]
    [InlineData("""{"code":null}""")]
    [InlineData("""{"code":2147483648}""")]
    [InlineData("""{"code":{}}""")]
    [InlineData("""{"message":[]}""")]
    [InlineData("""{"errors":[null]}""")]
    [InlineData("""{"errors":[42]}""")]
    [InlineData("""{"errors":{"name":{"_errors":"invalid"}}}""")]
    [InlineData("""{"errors":{"name":{"_errors":[42]}}}""")]
    [InlineData("""{"errors":{"name":false}}""")]
    public void MalformedModeledValuesAreRejectedInsteadOfSkipped(string json)
        => Assert.Throws<JsonSerializationException>(() => Parse(json));

    private static API.DiscordError Parse(string json, MissingMemberHandling missingMemberHandling = MissingMemberHandling.Ignore,
        NullValueHandling nullValueHandling = NullValueHandling.Include)
    {
        using var input = new StringReader(json);
        using var reader = new JsonTextReader(input) { DateParseHandling = DateParseHandling.None };
        return Assert.IsType<API.DiscordError>(new DiscordErrorConverter().ReadJson(reader, typeof(API.DiscordError), null,
            new JsonSerializer { MissingMemberHandling = missingMemberHandling, NullValueHandling = nullValueHandling }));
    }
}
