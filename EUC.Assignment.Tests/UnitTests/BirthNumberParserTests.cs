using EUC.Assignment.Contracts.Enums;
using EUC.Assignment.Web.Models;
using EUC.Assignment.Web.Services;

namespace EUC.Assignment.Tests;

public class BirthNumberParserTests
{
    private BirthNumberParser _parser;

    [SetUp]
    public void SetUp()
    {
        _parser = new BirthNumberParser();
    }

    [Test]
    public void Parse_ValidMaleBirthNumberWithSlash_ReturnsExpectedResult()
    {
        const string input = "850507/4444";

        BirthNumberParseResult result = _parser.Parse(input);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.BirthDate, Is.EqualTo(new DateOnly(1985, 5, 7)));
            Assert.That(result.Gender, Is.EqualTo(GenderType.Male));
        });
    }

    [Test]
    public void Parse_ValidMaleBirthNumberWithoutSlash_ReturnsExpectedResult()
    {
        const string input = "8505074444";

        BirthNumberParseResult result = _parser.Parse(input);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.BirthDate, Is.EqualTo(new DateOnly(1985, 5, 7)));
            Assert.That(result.Gender, Is.EqualTo(GenderType.Male));
        });
    }

    [Test]
    public void Parse_ValidFemaleBirthNumber_ReturnsExpectedResult()
    {
        const string input = "955621/1234";

        BirthNumberParseResult result = _parser.Parse(input);

        Assert.That(result, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(result.BirthDate, Is.EqualTo(new DateOnly(1995, 6, 21)));
            Assert.That(result.Gender, Is.EqualTo(GenderType.Female));
        });
    }

    [Test]
    public void Parse_InvalidFormat_ReturnsNull()
    {
        const string input = "abcde";

        BirthNumberParseResult result = _parser.Parse(input);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void Parse_InvalidDate_ReturnsNull()
    {
        const string input = "990231/4444";

        BirthNumberParseResult result = _parser.Parse(input);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void Parse_InvalidMonth_ReturnsNull()
    {
        const string input = "991531/4444";

        BirthNumberParseResult result = _parser.Parse(input);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void Parse_EmptyOrWhitespace_ReturnsNull()
    {
        Assert.That(_parser.Parse(""), Is.Null);
        Assert.That(_parser.Parse("   "), Is.Null);
        Assert.That(_parser.Parse(null), Is.Null);
    }
}
