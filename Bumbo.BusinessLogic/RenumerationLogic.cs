using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Bumbo.BusinessLogic.Models;
using Bumbo.DataAccess.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.BusinessLogic
{
	public class RenumerationLogic
	{
		public byte[] ShiftsToExcel(List<ShiftWorked> shiftsWorked, string week,
			List<ShiftWorkedHourlySurcharge> shiftWorkedHourlySurcharges)
		{
			using (XLWorkbook workbook = new XLWorkbook())
			{
				IXLWorksheet worksheet = workbook.Worksheets.Add("verloning");
				int currentRow = 1;
				worksheet = AddHeaderToExcel(worksheet, currentRow);
				currentRow++;
				worksheet.Cell(currentRow, 1).Value = $"WeekNr:{week}";
				currentRow++;
				AddHeaderToExcel(worksheet, currentRow);
				currentRow++;
				foreach (ShiftWorkedHourlySurcharge shift in shiftWorkedHourlySurcharges)
				{
					int hours = (int)(shift.ShiftWorked.End - shift.ShiftWorked.Begin).TotalHours;
					foreach (string key in shift.SurchargeAmountOfHours.Keys)
					{
						worksheet.Cell(currentRow, 1).Value = shift.ShiftWorked.EmployeeId;
						string name = "";
						if (shift.ShiftWorked.Employee.Infix == null)
						{
							name = $"{shift.ShiftWorked.Employee.FirstName} {shift.ShiftWorked.Employee.LastName}";
						}
						else
						{
							name = $"{shift.ShiftWorked.Employee.FirstName} {shift.ShiftWorked.Employee.Infix} {shift.ShiftWorked.Employee.LastName}";
						}

						worksheet.Cell(currentRow, 2).Value = name;
						worksheet.Cell(currentRow, 3).Value = shift.SurchargeAmountOfHours[key].ToString(CultureInfo.CurrentCulture);
						worksheet.Cell(currentRow, 4).Value = $"{key}%";
						currentRow++;
						hours -= (int) shift.SurchargeAmountOfHours[key];
					}

					if (hours != 0)
					{
						worksheet.Cell(currentRow, 1).Value = shift.ShiftWorked.EmployeeId;
						string name = "";
						if (shift.ShiftWorked.Employee.Infix == null)
						{
							name = $"{shift.ShiftWorked.Employee.FirstName} {shift.ShiftWorked.Employee.LastName}";
						}
						else
						{
							name = $"{shift.ShiftWorked.Employee.FirstName} {shift.ShiftWorked.Employee.Infix} {shift.ShiftWorked.Employee.LastName}";
						}

						worksheet.Cell(currentRow, 2).Value = name;
						worksheet.Cell(currentRow, 3).Value = hours.ToString(CultureInfo.CurrentCulture);
						worksheet.Cell(currentRow, 4).Value = "0%";
						currentRow++;
					}
				}

				using (MemoryStream stream = new MemoryStream())
				{
					workbook.SaveAs(stream);
					return stream.ToArray();
				}
			}
		}

		private IXLWorksheet AddHeaderToExcel(IXLWorksheet worksheet, int currentRow)
		{
			worksheet.Cell(currentRow, 1).Value = "BID";
			worksheet.Cell(currentRow, 2).Value = "Naam";
			worksheet.Cell(currentRow, 3).Value = "Uren";
			worksheet.Cell(currentRow, 4).Value = "Toeslag";

			return worksheet;
		}
	}
}
