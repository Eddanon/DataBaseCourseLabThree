using System;
using System.Collections.Generic;
using System.Text;

namespace DateBaseCourseLabThree.Enums
{
    internal enum ErrorMessages
    {
        // Common
        InvalidMenuChoice,
        NonIntegerValue,
        InvalidNameLength,
        ImpossibleDate,
        IncorrectDateFormat,

        // Student
        NonTwelveDigitSsn,
        InvalidBirthYear,
        SsnAlreadyExists,
    }
}
