using System.Collections;
using System.Reflection;
using System.Text;

namespace MrKWatkins.Ast.Tests;

public sealed class PropertiesTests : EqualityTestFixture
{
    [Test]
    public void TryGet_Nullability()
    {
        var value = typeof(Properties).GetMethod(nameof(Properties.TryGet))!.GetParameters()[1];
        var attribute = GetNullabilityAttribute(value, "MaybeNullWhenAttribute");
        attribute.GetType().GetProperty("ReturnValue")!.GetValue(attribute).Should().Equal(false);
    }

    [Test]
    public void GetOrDefault_Nullability()
    {
        var method = typeof(Properties).GetMethod(nameof(Properties.GetOrDefault))!;
        var attribute = GetNullabilityAttribute(method.ReturnParameter, "NotNullIfNotNullAttribute");
        attribute.GetType().GetProperty("ParameterName")!.GetValue(attribute).Should().Equal(method.GetParameters()[1].Name);
    }

    [Pure]
    private static Attribute GetNullabilityAttribute(ParameterInfo parameter, string name)
    {
        var type = typeof(Properties).Assembly.GetType($"System.Diagnostics.CodeAnalysis.{name}", true)!;
        type.IsNotPublic.Should().BeTrue();
        return parameter.GetCustomAttribute(type)!;
    }

    [Test]
    public void GetOrThrow()
    {
        var properties = new Properties();
        properties.Set("One", 1);
        properties.Set("Two", "2");

        properties.GetOrThrow<int>("One").Should().Equal(1);
        properties.GetOrThrow<string>("Two").Should().Equal("2");
    }

    [Test]
    public void GetOrThrow_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", 1);

        properties.Invoking(p => p.GetOrThrow<string>("Key"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void GetOrThrow_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.Invoking(p => p.GetOrThrow<string>("Two"))
            .Should().Throw<KeyNotFoundException>()
            .That.Should().HaveMessage("No value for property with key \"Two\".");
    }

    [Test]
    public void GetOrThrow_CachedField_Class()
    {
        var properties = new Properties();
        properties.Set("One", "1");

        string? cachedString = null;

        properties.GetOrThrow("One", ref cachedString).Should().Equal("1");

        cachedString = "Test";

        properties.GetOrThrow("One", ref cachedString).Should().Equal("Test");
    }

    [Test]
    public void GetOrThrow_CachedField_Class_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", "1");

        string? cachedString = null;
        properties.Invoking(p => p.GetOrThrow("Key", ref cachedString))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void GetOrThrow_CachedField_Class_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();
        properties.Set("One", "1");

        string? cachedString = null;
        properties.Invoking(p => p.GetOrThrow("Two", ref cachedString))
            .Should().Throw<KeyNotFoundException>()
            .That.Should().HaveMessage("No value for property with key \"Two\".");
    }

    [Test]
    public void GetOrThrow_CachedField_Struct()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        int? cachedInt = null;

        properties.GetOrThrow("One", ref cachedInt).Should().Equal(1);

        cachedInt = 2;

        properties.GetOrThrow("One", ref cachedInt).Should().Equal(2);
    }

    [Test]
    public void GetOrThrow_CachedField_Struct_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", 1);

        int? cachedInt = null;
        properties.Invoking(p => p.GetOrThrow("Key", ref cachedInt))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void GetOrThrow_CachedField_Struct_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        int? cachedInt = null;
        properties.Invoking(p => p.GetOrThrow("Two", ref cachedInt))
            .Should().Throw<KeyNotFoundException>()
            .That.Should().HaveMessage("No value for property with key \"Two\".");
    }

    [Test]
    public void GetOrThrow_ExceptionCreator()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        Exception Creator() => new InvalidOperationException("Test");

        properties.GetOrThrow<int>("One", Creator).Should().Equal(1);
    }

    [Test]
    public void GetOrThrow_ExceptionCreator_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();

        var exception = new InvalidOperationException("Test");

        Exception Creator() => exception;

        properties.Invoking(p => p.GetOrThrow<string>("Key", Creator))
            .Should().Throw<InvalidOperationException>()
            .That.Should().BeTheSameInstanceAs(exception);
    }

    [Test]
    public void GetOrThrow_CachedField_Class_ExceptionCreator()
    {
        var properties = new Properties();
        properties.Set("Key", "Value");

        Exception Creator() => new InvalidOperationException("Test");

        string? cachedString = null;
        properties.GetOrThrow("Key", ref cachedString, Creator).Should().Equal("Value");
        cachedString.Should().Equal("Value");
    }

    [Test]
    public void GetOrThrow_CachedField_Class_ExceptionCreator_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();

        var exception = new InvalidOperationException("Test");

        Exception Creator() => exception;

        string? cachedString = null;
        properties.Invoking(p => p.GetOrThrow("Key", ref cachedString, Creator))
            .Should().Throw<InvalidOperationException>()
            .That.Should().BeTheSameInstanceAs(exception);
    }

    [Test]
    public void GetOrThrow_CachedField_Struct_ExceptionCreator()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        Exception Creator() => new InvalidOperationException("Test");

        int? cachedInt = null;
        properties.GetOrThrow("One", ref cachedInt, Creator).Should().Equal(1);
        cachedInt.Should().Equal(1);

        properties.GetOrThrow("One", ref cachedInt, Creator).Should().Equal(1);
        cachedInt.Should().Equal(1);
    }

    [Test]
    public void GetOrThrow_CachedField_Struct_ExceptionCreator_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();

        var exception = new InvalidOperationException("Test");

        Exception Creator() => exception;

        int? cachedInt = null;
        properties.Invoking(p => p.GetOrThrow("Key", ref cachedInt, Creator))
            .Should().Throw<InvalidOperationException>()
            .That.Should().BeTheSameInstanceAs(exception);
    }

    [Test]
    public void GetOrThrow_KeyedExceptionCreator()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        Exception Creator(string key) => new InvalidOperationException("Test");

        properties.GetOrThrow<int>("One", Creator).Should().Equal(1);
    }

    [Test]
    public void GetOrThrow_KeyedExceptionCreator_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();

        var exception = new InvalidOperationException("Test");

        Exception Creator(string key)
        {
            key.Should().Equal("Key");
            return exception;
        }

        properties.Invoking(p => p.GetOrThrow<string>("Key", Creator))
            .Should().Throw<InvalidOperationException>()
            .That.Should().BeTheSameInstanceAs(exception);
    }

    [Test]
    public void GetOrThrow_CachedField_Class_KeyedExceptionCreator()
    {
        var properties = new Properties();
        properties.Set("Key", "Value");

        Exception Creator(string key) => new InvalidOperationException("Test");

        string? cachedString = null;
        properties.GetOrThrow("Key", ref cachedString, Creator).Should().Equal("Value");
        cachedString.Should().Equal("Value");
    }

    [Test]
    public void GetOrThrow_CachedField_Class_KeyedExceptionCreator_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();

        var exception = new InvalidOperationException("Test");

        Exception Creator(string key)
        {
            key.Should().Equal("Key");
            return exception;
        }

        string? cachedString = null;
        properties.Invoking(p => p.GetOrThrow("Key", ref cachedString, Creator))
            .Should().Throw<InvalidOperationException>()
            .That.Should().BeTheSameInstanceAs(exception);
    }

    [Test]
    public void GetOrThrow_CachedField_Struct_KeyedExceptionCreator()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        Exception Creator(string key) => new InvalidOperationException("Test");

        int? cachedInt = null;
        properties.GetOrThrow("One", ref cachedInt, Creator).Should().Equal(1);
        cachedInt.Should().Equal(1);

        properties.GetOrThrow("One", ref cachedInt, Creator).Should().Equal(1);
        cachedInt.Should().Equal(1);
    }

    [Test]
    public void GetOrThrow_CachedField_Struct_KeyedExceptionCreator_ThrowsIfNoValueFoundForKey()
    {
        var properties = new Properties();

        var exception = new InvalidOperationException("Test");

        Exception Creator(string key)
        {
            key.Should().Equal("Key");
            return exception;
        }

        int? cachedInt = null;
        properties.Invoking(p => p.GetOrThrow("Key", ref cachedInt, Creator))
            .Should().Throw<InvalidOperationException>()
            .That.Should().BeTheSameInstanceAs(exception);
    }

    [Test]
    public void GetOrThrow_ThrowsIfValueWithDifferentTypeFound()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.Invoking(p => p.GetOrThrow<string>("One"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type Int32; cannot change to String.");
    }

    [Test]
    public void GetOrThrow_CachedField_Class_ThrowsIfValueWithDifferentTypeFound()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        string? cachedString = null;
        properties.Invoking(p => p.GetOrThrow("One", ref cachedString))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type Int32; cannot change to String.");
    }

    [Test]
    public void GetOrThrow_CachedField_Struct_ThrowsIfValueWithDifferentTypeFound()
    {
        var properties = new Properties();
        properties.Set("One", "1");

        int? cachedInt = null;
        properties.Invoking(p => p.GetOrThrow("One", ref cachedInt))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type String; cannot change to Int32.");
    }

    [Test]
    public void GetOrDefault()
    {
        var properties = new Properties();
        properties.Set("One", 1);
        properties.Set("Two", "2");

        properties.GetOrDefault<int>("One").Should().Equal(1);
        properties.GetOrDefault<string>("Two").Should().Equal("2");
    }

    [Test]
    public void GetOrDefault_ReturnsTheDefaultIfNoValueFoundForKey()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.GetOrDefault<string>("Two").Should().BeNull();
        properties.GetOrDefault("Two", "Default").Should().Equal("Default");

        properties.GetOrDefault<int>("Two").Should().Equal(0);
        properties.GetOrDefault("Two", 123).Should().Equal(123);
    }

    [Test]
    public void GetOrDefault_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", 1);

        properties.Invoking(p => p.GetOrDefault<string>("Key"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void GetOrDefault_ThrowsIfValueWithDifferentTypeFound()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.Invoking(p => p.GetOrDefault<string>("One"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type Int32; cannot change to String.");
    }

    [Test]
    public void GetOrAdd_GetsExistingValue()
    {
        var properties = new Properties();
        properties.Set("Key", 1);

        properties.GetOrAdd("Key", ShouldNotBeCalled<int>).Should().Equal(1);
    }

    [Test]
    public void GetOrAdd_AddsNewValue()
    {
        var properties = new Properties();

        static string Creator(string key)
        {
            key.Should().Equal("Key");
            return "Value";
        }

        properties.GetOrAdd("Key", Creator).Should().Equal("Value");

        properties.GetOrThrow<string>("Key").Should().Equal("Value");
    }

    [Test]
    public void GetOrAdd_CanAddSubTypes()
    {
        var properties = new Properties();

        static string Creator(string key)
        {
            key.Should().Equal("Key");
            return "Value";
        }

        properties.GetOrAdd<object>("Key", Creator).Should().Equal("Value");

        properties.GetOrThrow<object>("Key").Should().Equal("Value");
    }

    [Test]
    public void GetOrAdd_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", 1);

        properties.Invoking(p => p.GetOrAdd("Key", ShouldNotBeCalled<string>))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void GetOrAdd_ThrowsIfValueWithDifferentTypeFound()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.Invoking(p => p.GetOrAdd("One", ShouldNotBeCalled<string>))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type Int32; cannot change to String.");
    }

    [Test]
    public void TryGet_ValueExists()
    {
        var properties = new Properties();
        properties.Set("One", 1);
        properties.Set("Two", "2");

        properties.TryGet<int>("One", out var one).Should().BeTrue();
        one.Should().Equal(1);

        properties.TryGet<string>("Two", out var two).Should().BeTrue();
        two.Should().Equal("2");
    }

    [Test]
    public void TryGet_ValueDoesNotExist()
    {
        var properties = new Properties();

        properties.TryGet<int>("One", out _).Should().BeFalse();
        properties.TryGet<string>("Two", out _).Should().BeFalse();
    }

    [Test]
    public void TryGet_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", 1);

        properties.Invoking(p => p.TryGet<string>("Key", out _))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void TryGet_ThrowsIfValueWithDifferentTypeFound()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.Invoking(p => p.TryGet<string>("One", out _))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type Int32; cannot change to String.");
    }

    [Test]
    public void ContainsKey()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.ContainsKey("One").Should().BeTrue();
        properties.ContainsKey("Two").Should().BeFalse();
    }

    [Test]
    public void Count()
    {
        var properties = new Properties();
        properties.Count.Should().Equal(0);

        properties.Set("One", 1);
        properties.Count.Should().Equal(1);

        properties.SetMultiple("Two", [1, 2]);
        properties.Count.Should().Equal(2);

        properties.AddToMultiple("Two", 3);
        properties.Count.Should().Equal(2);
    }

    [Test]
    public void Set()
    {
        var properties = new Properties();
        properties.GetOrDefault<int>("Key").Should().Equal(0);

        properties.Set("Key", 1);
        properties.GetOrDefault<int>("Key").Should().Equal(1);

        properties.Set("Key", 2);
        properties.GetOrDefault<int>("Key").Should().Equal(2);
    }

    [Test]
    public void Set_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", 1);

        properties.Invoking(p => p.Set("Key", 1))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void Set_ThrowsIfExistingValueOfADifferentType()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.Invoking(p => p.Set("One", "1"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type Int32; cannot change to String.");
    }

    [Test]
    public void Set_CanAddSubTypes()
    {
        var properties = new Properties();

        properties.Set<object>("Key", "Value");

        properties.GetOrThrow<object>("Key").Should().Equal("Value");
    }

    [Test]
    public void Set_CachedField_Class()
    {
        var properties = new Properties();

        properties.Set("Key", "Value", out var cachedField);
        cachedField.Should().Equal("Value");
        properties.GetOrDefault<string>("Key").Should().Equal("Value");

        properties.Set("Key", "Test", out cachedField);
        cachedField.Should().Equal("Test");
        properties.GetOrDefault<string>("Key").Should().Equal("Test");
    }

    [Test]
    public void Set_CachedField_Class_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", "Value1");

        properties.Invoking(p => p.Set("Key", "Value1", out _))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void Set_CachedField_Class_ThrowsIfExistingValueOfADifferentType()
    {
        var properties = new Properties();
        properties.Set("One", "Value1");

        properties.Invoking(p => p.Set("One", new StringBuilder(), out _))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type String; cannot change to StringBuilder.");
    }

    [Test]
    public void Set_CachedField_Class_CanAddSubTypes()
    {
        var properties = new Properties();

        properties.Set<object>("Key", "Value", out var cachedString);

        cachedString.Should().Equal("Value");
        properties.GetOrThrow<object>("Key").Should().Equal("Value");
    }

    [Test]
    public void Set_CachedField_Struct()
    {
        var properties = new Properties();

        properties.Set("Key", 1, out var cachedField);
        cachedField.Should().Equal(1);
        properties.GetOrDefault<int>("Key").Should().Equal(1);

        properties.Set("Key", 3, out cachedField);
        cachedField.Should().Equal(3);
        properties.GetOrDefault<int>("Key").Should().Equal(3);
    }

    [Test]
    public void Set_CachedField_Struct_ThrowsIfValueIsAMultiple()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", 1);

        properties.Invoking(p => p.Set("Key", 1, out _))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has multiple values.");
    }

    [Test]
    public void Set_CachedField_Struct_ThrowsIfExistingValueOfADifferentType()
    {
        var properties = new Properties();
        properties.Set("One", 1);

        properties.Invoking(p => p.Set("One", 3M, out _))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has a value of type Int32; cannot change to Decimal.");
    }

    [Test]
    public void GetMultiple()
    {
        var properties = new Properties();

        properties.GetMultiple<int>("Key").Should().BeEmpty();

        properties.AddToMultiple("Key", 1);
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1);

        properties.AddToMultiple("Key", 2);
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1, 2);
    }

    [Test]
    public void GetMultiple_ThrowsIfValueIsASingle()
    {
        var properties = new Properties();
        properties.Set("Key", 1);

        properties.Invoking(p => p.GetMultiple<string>("Key"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" is a single value.");
    }

    [Test]
    public void GetMultiple_ThrowsIfValueWithDifferentTypeFound()
    {
        var properties = new Properties();
        properties.AddToMultiple("Key", 1);

        properties.Invoking(p => p.GetMultiple<string>("Key"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" has values of type Int32; cannot change to String.");
    }

    [Test]
    public void SetMultiple()
    {
        var properties = new Properties();
        properties.GetMultiple<int>("Key").Should().BeEmpty();

        properties.SetMultiple("Key", [1]);
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1);

        properties.SetMultiple("Key", [1, 2]);
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1, 2);
    }

    [Test]
    public void SetMultiple_ThrowsIfValueIsASingle()
    {
        var properties = new Properties();
        properties.Set("Key", 1);

        properties.Invoking(p => p.SetMultiple("Key", [1, 2]))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" is a single value.");
    }

    [Test]
    public void SetMultiple_ThrowsIfExistingValueOfADifferentType()
    {
        var properties = new Properties();
        properties.SetMultiple("One", [1, 2]);

        properties.Invoking(p => p.SetMultiple("One", ["1", "2"]))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has values of type Int32; cannot change to String.");
    }

    [Test]
    public void SetMultiple_ThrowsIfValueIsNull()
    {
        var properties = new Properties();

        properties.Invoking(p => p.SetMultiple<string>("One", null!))
            .Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void SetMultiple_CanAddSubTypes()
    {
        var properties = new Properties();

        properties.SetMultiple<object>("Key", ["Value"]);

        properties.GetMultiple<object>("Key").Should().SequenceEqual("Value");
    }

    [Test]
    public void AddToMultiple()
    {
        var properties = new Properties();
        properties.GetMultiple<int>("Key").Should().BeEmpty();

        properties.AddToMultiple("Key", 1);
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1);

        properties.AddToMultiple("Key", 2);
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1, 2);
    }

    [Test]
    public void AddToMultiple_ThrowsIfValueIsASingle()
    {
        var properties = new Properties();
        properties.Set("Key", 1);

        properties.Invoking(p => p.AddToMultiple("Key", 1))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" is a single value.");
    }

    [Test]
    public void AddToMultiple_ThrowsIfExistingValueOfADifferentType()
    {
        var properties = new Properties();
        properties.AddToMultiple("One", 1);

        properties.Invoking(p => p.AddToMultiple("One", "2"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has values of type Int32; cannot change to String.");
    }

    [Test]
    public void AddToMultiple_CanAddSubTypes()
    {
        var properties = new Properties();

        properties.AddToMultiple<object>("Key", "Value");

        properties.GetMultiple<object>("Key").Should().SequenceEqual("Value");
    }

    [Test]
    public void TryAddToMultiple()
    {
        var properties = new Properties();
        properties.GetMultiple<int>("Key").Should().BeEmpty();

        properties.TryAddToMultiple("Key", 1).Should().BeTrue();
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1);

        properties.TryAddToMultiple("Key", 2).Should().BeTrue();
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1, 2);

        properties.TryAddToMultiple("Key", 1).Should().BeFalse();
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1, 2);
    }

    [Test]
    public void TryAddToMultiple_ValueComparer()
    {
        var properties = new Properties();
        properties.TryAddToMultiple("Key", "One", StringComparer.OrdinalIgnoreCase).Should().BeTrue();
        properties.GetMultiple<string>("Key").Should().SequenceEqual("One");

        properties.TryAddToMultiple("Key", "one", StringComparer.OrdinalIgnoreCase).Should().BeFalse();
        properties.GetMultiple<string>("Key").Should().SequenceEqual("One");

        properties.TryAddToMultiple("Key", "one").Should().BeTrue();
        properties.GetMultiple<string>("Key").Should().SequenceEqual("One", "one");
    }

    [Test]
    public void TryAddToMultiple_ThrowsIfValueIsASingle()
    {
        var properties = new Properties();
        properties.Set("Key", 1);

        properties.Invoking(p => p.TryAddToMultiple("Key", 1))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" is a single value.");
    }

    [Test]
    public void TryAddToMultiple_ThrowsIfExistingValueOfADifferentType()
    {
        var properties = new Properties();
        properties.AddToMultiple("One", 1);

        properties.Invoking(p => p.TryAddToMultiple("One", "2"))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has values of type Int32; cannot change to String.");
    }

    [Test]
    public void TryAddToMultiple_CanAddSubTypes()
    {
        var properties = new Properties();

        properties.TryAddToMultiple<object>("Key", "Value").Should().BeTrue();

        properties.GetMultiple<object>("Key").Should().SequenceEqual("Value");
    }

    [Test]
    public void AddRangeToMultiple()
    {
        var properties = new Properties();
        properties.GetMultiple<int>("Key").Should().BeEmpty();

        properties.AddRangeToMultiple("Key", [1, 2]);
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1, 2);

        properties.AddRangeToMultiple("Key", [3, 4]);
        properties.GetMultiple<int>("Key").Should().SequenceEqual(1, 2, 3, 4);
    }

    [Test]
    public void AddRangeToMultiple_ThrowsIfValueIsASingle()
    {
        var properties = new Properties();
        properties.Set("Key", 1);

        properties.Invoking(p => p.AddRangeToMultiple("Key", [1, 2]))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"Key\" is a single value.");
    }

    [Test]
    public void AddRangeToMultiple_ThrowsIfExistingValueOfADifferentType()
    {
        var properties = new Properties();
        properties.AddToMultiple("One", 1);

        properties.Invoking(p => p.AddRangeToMultiple("One", ["1", "2"]))
            .Should().Throw<InvalidOperationException>()
            .That.Should().HaveMessage("Property \"One\" has values of type Int32; cannot change to String.");
    }

    [Test]
    public void AddRangeToMultiple_CanAddSubTypes()
    {
        var properties = new Properties();

        properties.AddRangeToMultiple<object>("Key", ["1", "2"]);

        properties.GetMultiple<object>("Key").Should().SequenceEqual("1", "2");
    }

    [Test]
    public void Copy()
    {
        var properties = new Properties();
        properties.Set("SingleOne", 1);
        properties.Set("SingleTwo", "Two");
        properties.Set<object>("SingleThree", "Two");

        properties.SetMultiple("MultipleOne", [1, 2]);
        properties.SetMultiple("MultipleTwo", ["1", "2"]);
        properties.SetMultiple("MultipleThree", new object[] { 1, "2" });

        var copy = properties.Copy();
        copy.GetOrThrow<int>("SingleOne").Should().Equal(1);
        copy.GetOrThrow<string>("SingleTwo").Should().Equal("Two");
        copy.GetOrThrow<object>("SingleThree").Should().Equal("Two");

        copy.GetMultiple<int>("MultipleOne").Should().SequenceEqual(1, 2);
        copy.GetMultiple<string>("MultipleTwo").Should().SequenceEqual("1", "2");
        copy.GetMultiple<object>("MultipleThree").Should().SequenceEqual(1, "2");

        // Mutating the copy should not change the original.
        copy.Set("SingleOne", 2);
        properties.GetOrThrow<int>("SingleOne").Should().Equal(1);

        copy.AddToMultiple("MultipleOne", 3);
        properties.GetMultiple<int>("MultipleOne").Should().SequenceEqual(1, 2);
    }

    [Test]
    public void Enumerate()
    {
        var properties = new Properties();
        properties.Set("SingleOne", 1);
        properties.Set("SingleTwo", "Two");
        properties.Set<object>("SingleThree", "Two");

        properties.SetMultiple("MultipleOne", [1, 2]);
        properties.SetMultiple("MultipleTwo", ["1", "2"]);
        properties.SetMultiple("MultipleThree", new object[] { 1, "2" });

        var expected = new KeyValuePair<string, object>[]
        {
            new("SingleOne", 1),
            new("SingleTwo", "Two"),
            new("SingleThree", "Two"),

            new("MultipleOne", properties.GetMultiple<int>("MultipleOne")),
            new("MultipleTwo", properties.GetMultiple<string>("MultipleTwo")),
            new("MultipleThree", properties.GetMultiple<object>("MultipleThree"))
        };

        properties.Should().SequenceEqual(expected);
        ((IEnumerable) properties).Should().SequenceEqual(expected.OfType<object>());
    }

    [Test]
    public void Equal_BothNull() => Properties.Equal(null, null).Should().BeTrue();

    [Test]
    public void Equal_NullAndEmpty()
    {
        var properties = new Properties();

        Properties.Equal(null, properties).Should().BeTrue();
        Properties.Equal(properties, null).Should().BeTrue();
    }

    [Test]
    public void Equal_BothEmpty() => Properties.Equal(new Properties(), new Properties()).Should().BeTrue();

    [Test]
    public void Equal()
    {
        var x = new Properties();
        x.Set("One", 1);
        x.Set("Two", "2");
        x.SetMultiple("Three", [3, 33]);

        var y = new Properties();
        y.Set("One", 1);
        y.Set("Two", "2");
        y.SetMultiple("Three", [3, 33]);

        Properties.Equal(x, y).Should().BeTrue();
        Properties.Equal(y, x).Should().BeTrue();
    }

    [Test]
    public void Equal_CountsDiffer()
    {
        var x = new Properties();
        x.Set("One", 1);

        var y = new Properties();
        y.Set("One", 1);
        y.Set("Two", 2);

        Properties.Equal(x, y).Should().BeFalse();
        Properties.Equal(y, x).Should().BeFalse();
    }

    [Test]
    public void Equal_KeysDiffer()
    {
        var x = new Properties();
        x.Set("One", 1);

        var y = new Properties();
        y.Set("Two", 2);

        Properties.Equal(x, y).Should().BeFalse();
    }

    [Test]
    public void Equal_SingleAndMultiple()
    {
        var x = new Properties();
        x.Set("One", 1);

        var y = new Properties();
        y.AddToMultiple("One", 1);

        Properties.Equal(x, y).Should().BeFalse();
    }

    [Test]
    public void Equal_ValueTypesDiffer()
    {
        var x = new Properties();
        x.Set("One", 1);

        var y = new Properties();
        y.Set("One", "1");

        Properties.Equal(x, y).Should().BeFalse();
    }

    [Test]
    public void Equal_SingleValuesDiffer()
    {
        var x = new Properties();
        x.Set("One", 1);

        var y = new Properties();
        y.Set("One", 2);

        Properties.Equal(x, y).Should().BeFalse();
    }

    [Test]
    public void Equal_MultipleValueCountsDiffer()
    {
        var x = new Properties();
        x.SetMultiple("One", [1, 2]);

        var y = new Properties();
        y.SetMultiple("One", [1]);

        Properties.Equal(x, y).Should().BeFalse();
    }

    [Test]
    public void Equal_MultipleValuesDiffer()
    {
        var x = new Properties();
        x.SetMultiple("One", [1, 2, 3]);

        var y = new Properties();
        y.SetMultiple("One", [1, 5, 3]);

        Properties.Equal(x, y).Should().BeFalse();
    }

    [Test]
    public void Equality()
    {
        var x = new Properties();
        x.Set("One", 1);
        x.SetMultiple("Two", [2, 22]);

        var y = new Properties();
        y.Set("One", 1);
        y.SetMultiple("Two", [2, 22]);

        AssertEqual(x, x, true);
        AssertEqual(x, y, true);

        var z = new Properties();
        z.Set("One", 2);
        z.SetMultiple("Two", [2, 22]);

        AssertEqual(x, z, false);
        AssertEqual(x, new Properties(), false);
        AssertEqual(x, null, false);
        AssertEqual(x, "Other", false);
    }

    [Test]
    public void Equality_NullOperands()
    {
        Properties?[] values = [null, null, new Properties()];

        (values[0] == values[1]).Should().BeTrue();
        (values[0] != values[1]).Should().BeFalse();
        (values[0] == values[2]).Should().BeFalse();
    }

    [DoesNotReturn]
    private static T ShouldNotBeCalled<T>(string _) => throw new InvalidOperationException("Should not be called.");
}