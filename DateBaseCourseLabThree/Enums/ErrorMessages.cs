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
        InvalidDateFormat,

        // Student
        NonTwelveDigitSsn,
        InvalidBirthYear,
        SsnAlreadyExists,

        // Employee
        InvalidEmployeePosition
    }
}
