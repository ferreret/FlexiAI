using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FlexiAI.Abstractions.Helpers;

namespace FlexiAI.Abstractions.Models;

public class Metadata : IDictionary<string, object?>
{
    private readonly Dictionary<string, object?> _items = new();

    public object? this[string key] { get => _items[key]; set => _items[key] = value; }

    public ICollection<string> Keys => _items.Keys;

    public ICollection<object?> Values => _items.Values;

    public int Count => _items.Count;

    public bool IsReadOnly => false;

    public void Add(string key, object? value) => _items.Add(key, value);

    public void Add(KeyValuePair<string, object?> item) => ((IDictionary<string, object?>)_items).Add(item);

    public void Clear() => _items.Clear();

    public bool Contains(KeyValuePair<string, object?> item) => _items.Contains(item);

    public bool ContainsKey(string key) => _items.ContainsKey(key);

    public void CopyTo(KeyValuePair<string, object?>[] array, int arrayIndex) => ((IDictionary<string, object?>)_items).CopyTo(array, arrayIndex);

    public IEnumerator<KeyValuePair<string, object?>> GetEnumerator() => _items.GetEnumerator();

    public bool Remove(string key) => _items.Remove(key);

    public bool Remove(KeyValuePair<string, object?> item) => ((IDictionary<string, object?>)_items).Remove(item);

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out object? value) => _items.TryGetValue(key, out value);

    IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();

    public T? GetValue<T>(string key, T? defaultValue = default)
    {
        if (_items.TryGetValue(key, out var value))
        {
            if (value is T typedValue)
            {
                return typedValue;
            }

            if (value is JsonElement jsonElement)
            {
                try
                {
                    return jsonElement.Deserialize<T>(JsonDefaults.Options);
                }
                catch
                {
                    return defaultValue;
                }
            }
        }
        return defaultValue;
    }
}
