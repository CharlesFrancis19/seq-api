// Copyright © Datalust and contributors.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Seq.Api.Serialization
{
    // A StringEnumConverter that additionally rejects values which do not correspond to a
    // defined member of the target enum type. The base converter silently casts integer
    // values (and numeric strings) to enum values that may not exist.
    class StrictEnumConverter : StringEnumConverter
    {
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var value = base.ReadJson(reader, objectType, existingValue, serializer);
            if (value == null)
                return null;

            var enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;
            if (!IsDefinedValue(enumType, value))
            {
                throw new JsonSerializationException(
                    $"Value '{value}' is not a defined member of the enum type '{enumType.Name}'.");
            }

            return value;
        }

        static bool IsDefinedValue(Type enumType, object value)
        {
            if (Enum.IsDefined(enumType, value))
                return true;

            if (enumType.GetCustomAttributes(typeof(FlagsAttribute), inherit: false).Length == 0)
                return false;

            // A combination of flags is valid when every bit it sets belongs to a defined member.
            var bits = Convert.ToInt64(value);
            var definedBits = 0L;
            foreach (var member in Enum.GetValues(enumType))
                definedBits |= Convert.ToInt64(member);

            return (bits & ~definedBits) == 0;
        }
    }
}
