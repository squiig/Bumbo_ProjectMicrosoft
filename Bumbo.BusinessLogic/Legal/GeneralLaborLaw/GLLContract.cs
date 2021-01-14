using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Bumbo.BusinessLogic.Helpers;
using Bumbo.BusinessLogic.Models;
using Bumbo.DataAccess;
using Bumbo.DataAccess.Helpers;
using Bumbo.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Employee = Bumbo.DataAccess.Models.Employee;

namespace Bumbo.BusinessLogic.Legal.GeneralLaborLaw
{
	using Conditions;

	/*
	 * When possible, classes like these should use decimal for floating points
	 * instead of float or double because we're talking about money,
	 * which generally requires max precision.
	 */
	public class GLLContract : ILaborContract
	{
		// Normalized percentages
		public const decimal SICK_PAYOUT_FRACTION = 0.7m;
		public const decimal _0_TO_6_ALLOWANCE = 0.5m;
		public const decimal _20_TO_21_ALLOWANCE = 1 / 3m;
		public const decimal _21_TO_24_ALLOWANCE = 0.5m;
		public const decimal SATURDAY_18_TO_24_ALLOWANCE = 0.5m;
		public const decimal SUNDAY_AND_HOLIDAY_ALLOWANCE = 1m;
		public const int MINUTES_UNTIL_FIRST_BREAK = 270; // 4.5 hours
		public const int MINUTES_UNTIL_SECOND_BREAK = 480; // 8 hours
		public const int FIRST_BREAK_MINUTES = 30;
		public const int SECOND_BREAK_MINUTES = 30;

		/*
		Feestdagen 2021
			Nieuwjaarsdag: vrijdag 1 januari 2021
			Goede vrijdag: vrijdag 2 april 2021
			Pasen(eerste en tweede paasdag) : zondag 4 en maandag 5 april 2021
			Koningsdag: dinsdag 27 april 2021
			Bevrijdingsdag: woensdag 5 mei 2021
			Hemelvaartsdag: donderdag 13 mei 2021
			Pinksteren(eerste en tweede pinksterdag) : zondag 23 mei en maandag 24 mei 2021
			Kerstmis(eerste en tweede kerstdag) : zaterdag 25 en zondag 26 december 2021
		*/

		// Holidays
		public static DateTime[] holidays = new DateTime[]
		{
			new DateTime(2021, 1, 1),
			new DateTime(2021, 4, 2),
			new DateTime(2021, 4, 4),
			new DateTime(2021, 4, 5),
			new DateTime(2021, 4, 27),
			new DateTime(2021, 5, 5),
			new DateTime(2021, 5, 13),
			new DateTime(2021, 5, 23),
			new DateTime(2021, 5, 24),
			new DateTime(2021, 12, 25),
			new DateTime(2021, 12, 26)
		};

		public ICollection<IWorkingCondition> Conditions { get; }

		public GLLContract(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			Conditions = new List<IWorkingCondition>()
			{
				new Max12HoursPerShift(userManager, roleManager),
				new Max60HoursPerWeek(),
				new YoungerMinorMax7PM(),
				new YoungerMinor12HoursPerSchoolWeek(),
				new YoungerMinor40HoursPerWeek(),
				new YoungerMinorMax5DaysPerWeek(),
				new YoungerMinorMax8HoursPerDay(userManager, roleManager),
				new OlderMinorMax9HoursPerDay(userManager, roleManager),
				new OlderMinorMax40HoursAverageOver4Weeks()
			};
		}

		public GLLContract()
		{
		}

		public List<ShiftWorkedHourlySurcharge> GetHourlySurcharges(List<ShiftWorked> shiftsWorked)
		{
			List<ShiftWorkedHourlySurcharge> shiftsWorkedHourlySurcharges = new List<ShiftWorkedHourlySurcharge>();
			foreach (ShiftWorked shift in shiftsWorked)
			{
				ShiftWorkedHourlySurcharge shiftWorkedHourlySurcharge = new ShiftWorkedHourlySurcharge
				{
					ShiftWorked = shift
				};

				if (shift.Begin.TimeOfDay.TotalHours < 6)
				{
					double earlyHours = 6 - shift.Begin.TimeOfDay.TotalHours;
					if (shiftWorkedHourlySurcharge.SurchargeAmountOfHours.ContainsKey(
						(_0_TO_6_ALLOWANCE * 100).ToString("F0")))
					{
						shiftWorkedHourlySurcharge.SurchargeAmountOfHours[(_0_TO_6_ALLOWANCE * 100).ToString("F0")] +=
							earlyHours;
					}
					else
					{
						shiftWorkedHourlySurcharge.SurchargeAmountOfHours.Add((_0_TO_6_ALLOWANCE * 100).ToString("F0"),
							earlyHours);
					}
				}
				else if (shift.End.TimeOfDay.TotalHours < 6) // unlikely, but whatever
				{
					double earlyHours = shift.End.TimeOfDay.TotalHours;
					if (shiftWorkedHourlySurcharge.SurchargeAmountOfHours.ContainsKey(
						(_0_TO_6_ALLOWANCE * 100).ToString("F0")))
					{
						shiftWorkedHourlySurcharge.SurchargeAmountOfHours[(_0_TO_6_ALLOWANCE * 100).ToString("F0")] +=
							earlyHours;
					}
					else
					{
						shiftWorkedHourlySurcharge.SurchargeAmountOfHours.Add((_0_TO_6_ALLOWANCE * 100).ToString("F0"),
							earlyHours);
					}
				}

				if (shift.Begin.DayOfWeek == DayOfWeek.Saturday)
				{
					if (shift.End.TimeOfDay.TotalHours > 18)
					{
						double lateHours = shift.End.TimeOfDay.TotalHours - 18;
						if (shiftWorkedHourlySurcharge.SurchargeAmountOfHours.ContainsKey(
							(SATURDAY_18_TO_24_ALLOWANCE * 100).ToString("F0")))
						{
							shiftWorkedHourlySurcharge.SurchargeAmountOfHours[
								(SATURDAY_18_TO_24_ALLOWANCE * 100).ToString("F0")] += lateHours;
						}
						else
						{
							shiftWorkedHourlySurcharge.SurchargeAmountOfHours.Add(
								(SATURDAY_18_TO_24_ALLOWANCE * 100).ToString("F0"), lateHours);
						}
					}
				}
				else
				{
					// this part COULD be more precise... could
					if (shift.Begin.TimeOfDay.TotalHours <= 20 && shift.End.TimeOfDay.TotalHours >= 21)
					{
						if (shiftWorkedHourlySurcharge.SurchargeAmountOfHours.ContainsKey(
							(_20_TO_21_ALLOWANCE * 100).ToString("F0")))
						{
							shiftWorkedHourlySurcharge.SurchargeAmountOfHours[
								(_20_TO_21_ALLOWANCE * 100).ToString("F0")] += 1;
						}
						else
						{
							shiftWorkedHourlySurcharge.SurchargeAmountOfHours.Add(
								(_20_TO_21_ALLOWANCE * 100).ToString("F0"), 1);
						}
					}

					if (shift.End.TimeOfDay.TotalHours > 21)
					{
						double lateHours = shift.End.TimeOfDay.TotalHours - 21;
						if (shiftWorkedHourlySurcharge.SurchargeAmountOfHours.ContainsKey(
							(_21_TO_24_ALLOWANCE * 100).ToString("F0")))
						{
							shiftWorkedHourlySurcharge.SurchargeAmountOfHours[
								(_21_TO_24_ALLOWANCE * 100).ToString("F0")] += lateHours;
						}
						else
						{
							shiftWorkedHourlySurcharge.SurchargeAmountOfHours.Add(
								(_21_TO_24_ALLOWANCE * 100).ToString("F0"),
								lateHours);
						}
					}
				}

				if (shift.Begin.DayOfWeek == DayOfWeek.Sunday ||
				    holidays.Contains(shift.Begin.Date))
				{
					double sundayHours = (double) ((decimal) shift.End.Subtract(shift.Begin).TotalHours *
					                               SUNDAY_AND_HOLIDAY_ALLOWANCE);

					shiftWorkedHourlySurcharge.SurchargeAmountOfHours.Add(
						(SUNDAY_AND_HOLIDAY_ALLOWANCE * 100).ToString("F0"),
						sundayHours);
				}

				shiftsWorkedHourlySurcharges.Add(shiftWorkedHourlySurcharge);
			}

			return shiftsWorkedHourlySurcharges;
		}

		public decimal GetNormalizedShiftPayoutPercentage(IShift shift)
		{
			decimal basePayoutHours = (decimal) GetShiftHoursMinusBreaks(shift);
			decimal finalPayoutHours = basePayoutHours;

			using (ApplicationDbContext ctx = new ContextFactory().CreateDbContext(null))
			{
				Employee historicalEmployee = ctx.Employees
					.USP_GetHistoricalEmployees(shift.Begin)
					.FirstOrDefault(e => e.Id == shift.EmployeeId);

				if (historicalEmployee != null && historicalEmployee.IsSick)
				{
					return SICK_PAYOUT_FRACTION;
				}
			}

			if (shift.Begin.TimeOfDay.TotalHours < 6)
			{
				double earlyHours = 6 - shift.Begin.TimeOfDay.TotalHours;
				finalPayoutHours += (decimal) earlyHours * _0_TO_6_ALLOWANCE;
			}
			else if (shift.End.TimeOfDay.TotalHours < 6) // unlikely, but whatever
			{
				double earlyHours = shift.End.TimeOfDay.TotalHours;
				finalPayoutHours += (decimal) earlyHours * _0_TO_6_ALLOWANCE;
			}

			if (shift.Begin.DayOfWeek == DayOfWeek.Saturday)
			{
				if (shift.End.TimeOfDay.TotalHours > 18)
				{
					double lateHours = shift.End.TimeOfDay.TotalHours - 18;
					finalPayoutHours += (decimal) lateHours * SATURDAY_18_TO_24_ALLOWANCE;
				}
			}
			else
			{
				// this part COULD be more precise... could
				if (shift.Begin.TimeOfDay.TotalHours <= 20 && shift.End.TimeOfDay.TotalHours >= 21)
				{
					finalPayoutHours += _20_TO_21_ALLOWANCE;
				}

				if (shift.End.TimeOfDay.TotalHours > 21)
				{
					double lateHours = shift.End.TimeOfDay.TotalHours - 21;
					finalPayoutHours += (decimal) lateHours * _21_TO_24_ALLOWANCE;
				}
			}

			if (shift.Begin.DayOfWeek == DayOfWeek.Sunday) //TODO: or holiday
			{
				finalPayoutHours += basePayoutHours * SUNDAY_AND_HOLIDAY_ALLOWANCE;
			}

			return finalPayoutHours / basePayoutHours;
		}

		public double GetShiftHoursMinusBreaks(IShift shift)
		{
			double totalHours = shift.End.Subtract(shift.Begin).TotalHours;
			double payoutHours = totalHours;

			if (totalHours > MINUTES_UNTIL_FIRST_BREAK / 60d)
			{
				payoutHours -= FIRST_BREAK_MINUTES / 60d;
			}

			if (totalHours > MINUTES_UNTIL_SECOND_BREAK / 60d)
			{
				payoutHours -= SECOND_BREAK_MINUTES / 60d;
			}

			return payoutHours;
		}

		public double CalculteShiftPause(IShift shift)
		{
			double totalHours = shift.End.Subtract(shift.Begin).TotalHours;

			if (totalHours >= 9)
			{
				return 90;
			}

			if (totalHours >= 8)
			{
				return 60;
			}

			if (totalHours >= 4.5)
			{
				return 30;
			}

			return 0;
		}
	}
}
