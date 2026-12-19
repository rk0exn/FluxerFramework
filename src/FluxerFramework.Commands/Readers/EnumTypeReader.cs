using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace FluxerFramework.Commands
{
    internal static class EnumTypeReader
    {
        public static TypeReader GetReader(Type type)
        {
            Type baseType = Enum.GetUnderlyingType(type);
            // Enum backing types are finite; statically reference each closed reader.
            if (baseType == typeof(sbyte)) return new EnumTypeReader<sbyte>(type, PrimitiveParsers.Get<sbyte>());
            if (baseType == typeof(byte)) return new EnumTypeReader<byte>(type, PrimitiveParsers.Get<byte>());
            if (baseType == typeof(short)) return new EnumTypeReader<short>(type, PrimitiveParsers.Get<short>());
            if (baseType == typeof(ushort)) return new EnumTypeReader<ushort>(type, PrimitiveParsers.Get<ushort>());
            if (baseType == typeof(int)) return new EnumTypeReader<int>(type, PrimitiveParsers.Get<int>());
            if (baseType == typeof(uint)) return new EnumTypeReader<uint>(type, PrimitiveParsers.Get<uint>());
            if (baseType == typeof(long)) return new EnumTypeReader<long>(type, PrimitiveParsers.Get<long>());
            if (baseType == typeof(ulong)) return new EnumTypeReader<ulong>(type, PrimitiveParsers.Get<ulong>());
            if (baseType == typeof(bool)) return new EnumTypeReader<bool>(type, PrimitiveParsers.Get<bool>());
            if (baseType == typeof(char)) return new EnumTypeReader<char>(type, PrimitiveParsers.Get<char>());
            throw new NotSupportedException($"Unsupported enum backing type: {baseType}.");
        }
    }

    internal class EnumTypeReader<T> : TypeReader
    {
        private readonly IReadOnlyDictionary<string, object> _enumsByName;
        private readonly IReadOnlyDictionary<T, object> _enumsByValue;
        private readonly Type _enumType;
        private readonly TryParseDelegate<T> _tryParse;

        public EnumTypeReader(Type type, TryParseDelegate<T> parser)
        {
            _enumType = type;
            _tryParse = parser;

            var byNameBuilder = ImmutableDictionary.CreateBuilder<string, object>();
            var byValueBuilder = ImmutableDictionary.CreateBuilder<T, object>();

            foreach (var v in Enum.GetNames(_enumType))
            {
                var parsedValue = Enum.Parse(_enumType, v);
                byNameBuilder.Add(v.ToLower(), parsedValue);
                if (!byValueBuilder.ContainsKey((T)parsedValue))
                    byValueBuilder.Add((T)parsedValue, parsedValue);
            }

            _enumsByName = byNameBuilder.ToImmutable();
            _enumsByValue = byValueBuilder.ToImmutable();
        }

        /// <inheritdoc />
        public override Task<TypeReaderResult> ReadAsync(ICommandContext context, string input, IServiceProvider services)
        {
            object enumValue;

            if (_tryParse(input, out T baseValue))
            {
                if (_enumsByValue.TryGetValue(baseValue, out enumValue))
                    return Task.FromResult(TypeReaderResult.FromSuccess(enumValue));
                else
                    return Task.FromResult(TypeReaderResult.FromError(CommandError.ParseFailed, $"Value is not a {_enumType.Name}."));
            }
            else
            {
                if (_enumsByName.TryGetValue(input.ToLower(), out enumValue))
                    return Task.FromResult(TypeReaderResult.FromSuccess(enumValue));
                else
                    return Task.FromResult(TypeReaderResult.FromError(CommandError.ParseFailed, $"Value is not a {_enumType.Name}."));
            }
        }
    }
}
