using System;
using System.Collections.Generic;
using System.Linq;
using Ama.MultiValueDic;
using Xunit;

public class MultiValueDictionaryTests
{
    [Fact]
    public void Add_AddsValuesCorrectly()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Add("a", 2);
        dict.Add("b", 3);
        Assert.Equal(new[] { 1, 2 }, dict.Get("a").OrderBy(x => x));
        Assert.Equal(new[] { 3 }, dict.Get("b"));
    }

    [Fact]
    public void Remove_RemovesValueCorrectly()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Add("a", 2);
        dict.Remove("a", 1);
        Assert.Equal(new[] { 2 }, dict.Get("a"));
    }

    [Fact]
    public void RemoveAll_RemovesAllValuesForKey()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Add("a", 2);
        dict.RemoveAll("a");
        Assert.Empty(dict.Get("a"));
    }

    [Fact]
    public void Keys_ReturnsAllKeys()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Add("b", 2);
        Assert.Equal(new[] { "a", "b" }, dict.Keys.OrderBy(x => x));
    }

    [Fact]
    public void Values_ReturnsAllValues()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Add("a", 2);
        dict.Add("b", 3);
        Assert.Equal(new[] { 1, 2, 3 }, dict.Values.OrderBy(x => x));
    }

    [Fact]
    public void Flatten_ReturnsAllKeyValuePairs()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Add("a", 2);
        dict.Add("b", 3);
        var expected = new[] {
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("a", 2),
            new KeyValuePair<string, int>("b", 3)
        };
        Assert.Equal(expected, dict.Flatten().OrderBy(x => x.Key).ThenBy(x => x.Value));
    }

    [Fact]
    public void ContainsKey_ReturnsTrueIfKeyExists()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        Assert.True(dict.Contains("a"));
        Assert.False(dict.Contains("b"));
    }

    [Fact]
    public void ContainsKeyValue_ReturnsTrueIfKeyValueExists()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        Assert.True(dict.Contains("a", 1));
        Assert.False(dict.Contains("a", 2));
    }

    [Fact]
    public void ContainsKeyValues_ReturnsTrueIfAllValuesExistForKey()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Add("a", 2);
        Assert.True(dict.Contains("a", new[] { 1, 2 }));
        Assert.False(dict.Contains("a", new[] { 1, 3 }));
    }

    [Fact]
    public void IsEmpty_ReturnsTrueIfNoItems()
    {
        var dict = new MultiValueDictionary<string, int>();
        Assert.True(dict.IsEmpty);
        dict.Add("a", 1);
        Assert.False(dict.IsEmpty);
    }

    [Fact]
    public void Count_ReturnsNumberOfKeys()
    {
        var dict = new MultiValueDictionary<string, int>();
        Assert.Equal(0, dict.Count);
        dict.Add("a", 1);
        dict.Add("b", 2);
        Assert.Equal(2, dict.Count);
    }

    [Fact]
    public void GetEnumerator_ReturnsAllKeyValuePairs()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Add("a", 2);
        dict.Add("b", 3);
        var result = dict.ToList();
        Assert.Contains(result, x => x.Key == "a" && x.Value.Contains(1));
        Assert.Contains(result, x => x.Key == "a" && x.Value.Contains(2));
        Assert.Contains(result, x => x.Key == "b" && x.Value.Contains(3));
    }

    [Fact]
    public void Get_ReturnsEmptyForNonExistentKey()
    {
        var dict = new MultiValueDictionary<string, int>();
        var result = dict.Get("notfound");
        Assert.Empty(result);
    }

    [Fact]
    public void Remove_DoesNothingForNonExistentKey()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Remove("notfound", 1); // Should not throw
        Assert.Equal(new[] { 1 }, dict.Get("a"));
    }

    [Fact]
    public void Remove_DoesNothingForNonExistentValue()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.Remove("a", 99); // Should not throw
        Assert.Equal(new[] { 1 }, dict.Get("a"));
    }

    [Fact]
    public void RemoveAll_DoesNothingForNonExistentKey()
    {
        var dict = new MultiValueDictionary<string, int>();
        dict.Add("a", 1);
        dict.RemoveAll("notfound"); // Should not throw
        Assert.Equal(new[] { 1 }, dict.Get("a"));
    }
}
