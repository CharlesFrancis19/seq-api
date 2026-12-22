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

using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Seq.Api.Serialization
{
    // Marks non-nullable enum properties as required, so that a payload which omits such a
    // property fails deserialization instead of silently producing the enum type's default
    // value. Nullable enum properties remain optional (their PropertyType is the nullable
    // wrapper, not the enum type), and properties carrying a non-default Required setting
    // are left unchanged.
    class StrictEnumContractResolver : DefaultContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var property = base.CreateProperty(member, memberSerialization);

            if (property.Required == Required.Default &&
                property.PropertyType != null &&
                property.PropertyType.IsEnum)
            {
                property.Required = Required.Always;
            }

            return property;
        }
    }
}
