using System;
using System.Collections.Generic;
using System.Linq;
using FluxerFramework.Interop;
using NSubstitute;
using Xunit;

namespace FluxerFramework.Tests;

public class InteropInterfaceComponentTests
{
    [Fact]
    public void ContainerInterfacesPreserveConcreteKindsConstraintsAndIndependentChildren()
    {
        Discord.IComponentContainer[] sources = [new Discord.ComponentBuilderV2(), new Discord.ContainerBuilder(),
            new Discord.SectionBuilder(), new Discord.ActionRowBuilder()];
        Type[] expected = [typeof(FluxerFramework.ComponentBuilderV2), typeof(FluxerFramework.ContainerBuilder),
            typeof(FluxerFramework.SectionBuilder), typeof(FluxerFramework.ActionRowBuilder)];
        for (var index = 0; index < sources.Length; index++)
        {
            var source = sources[index];
            var child = new Discord.ButtonBuilder { Label = "before" };
            source.Components.Add(child);
            var target = source.ToFluxer();
            Assert.Equal(expected[index], target.GetType());
            Assert.Equal(source.MaxChildCount, target.MaxChildCount);
            Assert.Equal(source.SupportedComponentTypes.Select(static type => (FluxerFramework.ComponentType)type), target.SupportedComponentTypes);
            Assert.Equal("before", Assert.IsType<FluxerFramework.ButtonBuilder>(Assert.Single(target.Components)).Label);
            child.Label = "changed";
            source.Components.Clear();
            Assert.Equal("before", Assert.IsType<FluxerFramework.ButtonBuilder>(Assert.Single(target.Components)).Label);
            if (source is Discord.IStaticComponentContainer staticContainer)
                Assert.Equal(expected[index], staticContainer.ToFluxer().GetType());
            if (source is Discord.IInteractableComponentContainer interactable)
                Assert.IsType<FluxerFramework.ActionRowBuilder>(interactable.ToFluxer());
        }
    }

    [Fact]
    public void InterfaceDispatchRetainsSectionAccessoryAndContainerAppearance()
    {
        Discord.IStaticComponentContainer source = new Discord.ContainerBuilder
        {
            Id = 71, AccentColor = new Discord.Color(0x123456), IsSpoiler = true,
            Components = [new Discord.SectionBuilder
            {
                Id = 72, Accessory = new Discord.ButtonBuilder { Label = "go", CustomId = "route" },
                Components = [new Discord.TextDisplayBuilder { Content = "text" }]
            }]
        };
        var target = Assert.IsType<FluxerFramework.ContainerBuilder>(source.ToFluxer());
        Assert.Equal(71, target.Id);
        Assert.Equal(0x123456U, target.AccentColor.Value.RawValue);
        Assert.True(target.IsSpoiler);
        var section = Assert.IsType<FluxerFramework.SectionBuilder>(Assert.Single(target.Components));
        Assert.Equal(72, section.Id);
        Assert.Equal("route", Assert.IsType<FluxerFramework.ButtonBuilder>(section.Accessory).CustomId);
        Assert.Equal("text", Assert.IsType<FluxerFramework.TextDisplayBuilder>(Assert.Single(section.Components)).Content);
    }

    [Fact]
    public void BuiltNestedComponentsPreserveKindAndText()
    {
        var source = new Discord.ComponentBuilderV2(new Discord.ContainerBuilder
        {
            Id = 5, IsSpoiler = true, Components = [new Discord.TextDisplayBuilder { Content = "body" }]
        }).Build();
        Discord.INestedComponent nested = source;
        var target = Assert.IsType<FluxerFramework.MessageComponent>(nested.ToFluxer());
        var container = Assert.IsType<FluxerFramework.ContainerComponent>(Assert.Single(target.Components));
        Assert.True(container.IsSpoiler);
        Assert.Equal(5, container.Id);
        Assert.Equal("body", Assert.IsType<FluxerFramework.TextDisplayComponent>(Assert.Single(container.Components)).Content);
        Assert.IsType<FluxerFramework.ContainerComponent>(((Discord.INestedComponent)source.Components.Single()).ToFluxer());
    }

    [Fact]
    public void CyclesUnknownContainersAndDerivedKindsAreRejected()
    {
        var cyclic = new Discord.ContainerBuilder();
        cyclic.Components.Add(cyclic);
        Assert.Throws<NotSupportedException>(() => ((Discord.IComponentContainer)cyclic).ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((Discord.IStaticComponentContainer)cyclic).ToFluxer());
        Assert.Throws<NotSupportedException>(() => ((Discord.IComponentContainer)new DerivedContainer()).ToFluxer());
        Assert.Throws<NotSupportedException>(() => Substitute.For<Discord.IStaticComponentContainer>().ToFluxer());
        Assert.Throws<NotSupportedException>(() => Substitute.For<Discord.IInteractableComponentContainer>().ToFluxer());
        Assert.Throws<NotSupportedException>(() => Substitute.For<Discord.INestedComponent>().ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((Discord.IComponentContainer)null).ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((Discord.IStaticComponentContainer)null).ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((Discord.IInteractableComponentContainer)null).ToFluxer());
        Assert.Throws<ArgumentNullException>(() => ((Discord.INestedComponent)null).ToFluxer());
    }

    private sealed class DerivedContainer : Discord.ContainerBuilder;
}
