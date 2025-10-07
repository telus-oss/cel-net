// Copyright 2023 TELUS
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//      http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace Cel.Internal;

internal class CelNoSuchField
{
    public CelNoSuchField(string message)
    {
        Message = message;
    }

    public CelNoSuchField(string message, object? value, string? fieldName)
    {
        Message = message;
        Value = value;
        FieldName = fieldName;
    }

    public string Message { get; }
    public object? Value { get; set; }
    public string? FieldName { get; set; }
}