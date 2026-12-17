using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace YngveHestem.GenericParameterCollection.ParameterValueConverters.CustomConverters
{
    public class TimeSpanParameterConverter : IParameterValueConverter
    {
        public bool CanConvertFromParameter(ParameterType sourceType, Type targetType, JToken rawValue, ParameterCollection additionalInfo, IEnumerable<IParameterValueConverter> customConverters, JsonSerializer jsonSerializer)
        {
            if (sourceType == ParameterType.String)
            {
                if (rawValue == null)
                {
                    return false;
                }
                return targetType == typeof(TimeSpan) || targetType == typeof(string) || typeof(IEnumerable<DateTime>).IsAssignableFrom(targetType);
            }
            else if (sourceType == ParameterType.String_IEnumerable)
            {
                return typeof(IEnumerable<TimeSpan>).IsAssignableFrom(targetType) || typeof(IEnumerable<TimeSpan?>).IsAssignableFrom(targetType);
            }
            else
            {
                return false;
            }
        }

        public bool CanConvertFromValue(ParameterType targetType, Type sourceType, object value, ParameterCollection additionalInfo, IEnumerable<IParameterValueConverter> customConverters)
        {
            if (targetType == ParameterType.String && sourceType == typeof(TimeSpan))
            {
                return true;
            }
            else if (targetType == ParameterType.String_IEnumerable)
            {
                return typeof(IEnumerable<TimeSpan>).IsAssignableFrom(sourceType) || typeof(IEnumerable<TimeSpan?>).IsAssignableFrom(sourceType);
            }
            else
            {
                return false;
            }
        }

        public object ConvertFromParameter(ParameterType sourceType, Type targetType, JToken rawValue, ParameterCollection additionalInfo, IEnumerable<IParameterValueConverter> customConverters, JsonSerializer jsonSerializer)
        {
            if (sourceType == ParameterType.String && targetType == typeof(TimeSpan))
            {
                return rawValue.ToObject<TimeSpan>(jsonSerializer);
            }
            else if (sourceType == ParameterType.String_IEnumerable)
            {
                if (rawValue == null)
                {
                    return null;
                }
                if (typeof(IEnumerable<TimeSpan>).IsAssignableFrom(targetType))
                {
                    return rawValue.ToObject<IEnumerable<TimeSpan>>(jsonSerializer).ToCorrectIEnumerable(targetType);
                }
                else if (typeof(IEnumerable<TimeSpan?>).IsAssignableFrom(targetType))
                {
                    return rawValue.ToObject<IEnumerable<TimeSpan?>>(jsonSerializer).ToCorrectIEnumerable(targetType);
                }
            }

            throw new ArgumentException("The values was not supported to be converted by " + nameof(TimeSpanParameterConverter));
        }

        public JToken ConvertFromValue(ParameterType targetType, Type sourceType, object value, ParameterCollection additionalInfo, IEnumerable<IParameterValueConverter> customConverters, JsonSerializer jsonSerializer)
        {
            return JToken.FromObject(value, jsonSerializer);
        }
    }

}