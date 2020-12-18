using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Bumbo.DataAccess.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;

namespace Bumbo.BusinessLogic
{
	public class RenumerationLogic
	{
		public byte[] ShiftsToExcel(List<ShiftWorked> shiftsWorked, string week)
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
				foreach (ShiftWorked shiftWorked in shiftsWorked)
				{
					worksheet.Cell(currentRow, 1).Value = shiftWorked.EmployeeId;
					string name = "";
					if (shiftWorked.Employee.Infix == null)
					{
						name = $"{shiftWorked.Employee.FirstName} {shiftWorked.Employee.LastName}";
					}
					else
					{
						name = $"{shiftWorked.Employee.FirstName} {shiftWorked.Employee.Infix} {shiftWorked.Employee.LastName}";
					}

					worksheet.Cell(currentRow, 2).Value = name;
					worksheet.Cell(currentRow, 3).Value = (shiftWorked.End - shiftWorked.Begin).TotalHours.ToString(CultureInfo.CurrentCulture);
					worksheet.Cell(currentRow, 4).Value = "0%";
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
