namespace Lettuce.Collections.Tests;

public class BiDirectionalDictionaryTests {
    private static BiDirectionalDictionary<string, int> CreateDictionary() {
        BiDirectionalDictionary<string, int> dictionary = new BiDirectionalDictionary<string, int>();
        dictionary.Add("one", 1);
        dictionary.Add("two", 2);
        return dictionary;
    }

    [Fact]
    public void Add_AssociatesBothWays() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.Equal(1, dictionary.GetValue("one"));
        Assert.Equal("one", dictionary.GetKey(1));
        Assert.True(dictionary.ContainsKey("two"));
        Assert.True(dictionary.ContainsValue(2));
    }

    [Fact]
    public void Add_DuplicateKey_ThrowsAndAddsNothing() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.Throws<ArgumentException>("key", () => dictionary.Add("one", 3));
        Assert.Equal(1, dictionary.GetValue("one"));
        Assert.False(dictionary.ContainsValue(3));
    }

    [Fact]
    public void Add_DuplicateValue_ThrowsAndAddsNothing() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.Throws<ArgumentException>("value", () => dictionary.Add("three", 1));
        Assert.Equal("one", dictionary.GetKey(1));
        Assert.False(dictionary.ContainsKey("three"));
    }

    [Fact]
    public void Add_Null_ThrowsAndAddsNothing() {
        BiDirectionalDictionary<string, string> dictionary = new BiDirectionalDictionary<string, string>();

        Assert.Throws<ArgumentNullException>(() => dictionary.Add(null!, "value"));
        Assert.Throws<ArgumentNullException>(() => dictionary.Add("key", null!));
        Assert.False(dictionary.ContainsKey("key"));
        Assert.False(dictionary.ContainsValue("value"));
    }

    [Fact]
    public void GetValueAndGetKey_Missing_Throw() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.Throws<KeyNotFoundException>(() => dictionary.GetValue("three"));
        Assert.Throws<KeyNotFoundException>(() => dictionary.GetKey(3));
    }

    [Fact]
    public void TryGetValue_ReportsWhetherKeyExists() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.True(dictionary.TryGetValue("one", out int found));
        Assert.Equal(1, found);
        Assert.False(dictionary.TryGetValue("three", out int missing));
        Assert.Equal(0, missing);
    }

    [Fact]
    public void TryGetKey_ReportsWhetherValueExists() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.True(dictionary.TryGetKey(1, out string? found));
        Assert.Equal("one", found);
        Assert.False(dictionary.TryGetKey(3, out string? missing));
        Assert.Null(missing);
    }

    [Fact]
    public void RemoveByKey_RemovesBothWays() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.Equal(1, dictionary.RemoveByKey("one"));
        Assert.False(dictionary.ContainsKey("one"));
        Assert.False(dictionary.ContainsValue(1));
        Assert.Equal(2, dictionary.GetValue("two"));
    }

    [Fact]
    public void RemoveByValue_RemovesBothWays() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.Equal("one", dictionary.RemoveByValue(1));
        Assert.False(dictionary.ContainsKey("one"));
        Assert.False(dictionary.ContainsValue(1));
        Assert.Equal("two", dictionary.GetKey(2));
    }

    [Fact]
    public void Remove_Missing_ReturnsDefaultAndRemovesNothing() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        Assert.Equal(0, dictionary.RemoveByKey("three"));
        Assert.Null(dictionary.RemoveByValue(3));
        Assert.True(dictionary.ContainsKey("one"));
        Assert.True(dictionary.ContainsKey("two"));
    }

    [Fact]
    public void Remove_ThenAdd_AllowsNewAssociation() {
        BiDirectionalDictionary<string, int> dictionary = CreateDictionary();

        dictionary.RemoveByKey("one");
        dictionary.Add("uno", 1);

        Assert.Equal("uno", dictionary.GetKey(1));
    }
}
