using EUC.Assignment.Contracts.Enums;
using EUC.Assignment.Web.Models;
using System.Text.RegularExpressions;

namespace EUC.Assignment.Web.Services;

public sealed class BirthNumberParser : IBirthNumberParser
{
    private const string BirthNumberPattern =
        @"^(?<year>\d{2})(?<month>\d{2})(?<day>\d{2})(?:/?(?<suffix>\d{3,4}))?$";

    private const int FemaleBirthMonthToAdd = 50;

    private static readonly Regex BirthNumberRegex =
        new(BirthNumberPattern, RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public BirthNumberParseResult Parse(string birthNumber)
    {
        if (string.IsNullOrWhiteSpace(birthNumber))
            return null;

        birthNumber = birthNumber.Trim();

        var match = BirthNumberRegex.Match(birthNumber);
        if (!match.Success)
            return null;

        var yearPart = int.Parse(match.Groups["year"].Value);
        var monthPart = int.Parse(match.Groups["month"].Value);
        var dayPart = int.Parse(match.Groups["day"].Value);

        GenderType? gender = NormalizeMonthAndGetGender(ref monthPart);
        if (gender is null)
            return null;

        int fullYear = CalculateFullYear(yearPart);

        DateOnly birthDate;
        try
        {
            birthDate = new DateOnly(fullYear, monthPart, dayPart);
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }

        return new BirthNumberParseResult(birthDate, gender.Value);
    }

    private int CalculateFullYear(int yearPart)
    {
        var currentYear = DateTime.UtcNow.Year;
        var dividedYear = currentYear % 100;
        var currentCentury = currentYear - dividedYear;

        int fullYear = yearPart <= dividedYear
            ? currentCentury + yearPart
            : currentCentury - 100 + yearPart;

        return fullYear;
    }

    private GenderType? NormalizeMonthAndGetGender(ref int monthPart)
    {
        GenderType? result = null;

        if (monthPart > FemaleBirthMonthToAdd)
        {
            monthPart -= FemaleBirthMonthToAdd;
            result = GenderType.Female;
        }
        else
        {
            result = GenderType.Male;
        }

        if (monthPart is < 1 or > 12)
        {
            result = null;
        }

        return result;
    }
}
