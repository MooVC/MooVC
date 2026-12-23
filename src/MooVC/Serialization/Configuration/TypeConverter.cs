namespace MooVC.Serialization.Configuration
{
    using System.ComponentModel;
    using System.Globalization;
    using Light.GuardClauses;
    using static MooVC.Serialization.Configuration.TypeConverter_Resources;
    using Base = System.ComponentModel.TypeConverter;
    using SystemType = System.Type;

    /// <summary>
    /// Converts serialization strategy identifiers from configuration strings.
    /// </summary>
    public sealed class TypeConverter
        : Base
    {
        /// <inheritdoc/>
        public override bool CanConvertFrom(ITypeDescriptorContext context, SystemType sourceType)
        {
            _ = sourceType.MustNotBeNull(message: ConvertSourceTypeRequired);

            return (sourceType == typeof(string)) || base.CanConvertFrom(context, sourceType);
        }

        /// <inheritdoc/>
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value is string identifier)
            {
                return (Type)identifier;
            }

            return base.ConvertFrom(context, culture, value);
        }
    }
}