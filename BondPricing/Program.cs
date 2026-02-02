using System;
using System.Collections.Generic;
using System.Linq;

class Solution
{
	static void Main(string[] args)
	{
		try
		{
			// Read all 6 lines of input
			string maturityTimeInput = Console.ReadLine();
			string faceValueInput = Console.ReadLine();
			string couponTimesInput = Console.ReadLine();
			string couponAmountsInput = Console.ReadLine();
			string discountTimesInput = Console.ReadLine();
			string discountFactorsInput = Console.ReadLine();

			// Validate and parse Maturity / Face Value
			if (!ValidateAndParse(maturityTimeInput, faceValueInput,
				out double maturityTime, out double faceValue))
			{
				Console.WriteLine("Invalid Maturity / Face Value");
				return;
			}

			// Validate and parse Coupon Schedule
			if (!ValidateAndParseLists(couponTimesInput, couponAmountsInput,
				out List<double> couponTimes, out List<double> couponAmounts))
			{
				Console.WriteLine("Invalid Coupon Schedule");
				return;
			}

			// Validate and parse Discount Curve
			if (!ValidateAndParseLists(discountTimesInput, discountFactorsInput,
				out List<double> discountTimes, out List<double> discountFactors))
			{
				Console.WriteLine("Invalid Discount Curve");
				return;
			}

			// Calculate bond present value
			double bondPV = CalculateBondPV(maturityTime, faceValue,
				couponTimes, couponAmounts, discountTimes, discountFactors);

			// Output with exactly 2 decimal places
			Console.WriteLine($"{bondPV:F2}");
		}
		catch
		{
			// If any unexpected error occurs during parsing
			Console.WriteLine("Invalid Maturity / Face Value");
		}
	}

	static bool ValidateAndParse(string timeStr, string valueStr,
		out double time, out double value)
	{
		time = 0;
		value = 0;

		// Check if inputs are null or empty
		if (string.IsNullOrWhiteSpace(timeStr) || string.IsNullOrWhiteSpace(valueStr))
		{
			return false;
		}

		// Try to parse both values
		if (!double.TryParse(timeStr, out time) || !double.TryParse(valueStr, out value))
		{
			return false;
		}

		// Additional validation: values should be non-negative
		if (time < 0 || value < 0)
		{
			return false;
		}

		return true;
	}

	static bool ValidateAndParseLists(string timesStr, string valuesStr,
		out List<double> times, out List<double> values)
	{
		times = new List<double>();
		values = new List<double>();

		try
		{
			// Check if inputs are null or empty
			if (string.IsNullOrWhiteSpace(timesStr) || string.IsNullOrWhiteSpace(valuesStr))
			{
				return false;
			}

			// Parse the comma-separated lists
			times = timesStr.Split(',')
				.Select(s => s.Trim())
				.Where(s => !string.IsNullOrWhiteSpace(s))
				.Select(double.Parse)
				.ToList();

			values = valuesStr.Split(',')
				.Select(s => s.Trim())
				.Where(s => !string.IsNullOrWhiteSpace(s))
				.Select(double.Parse)
				.ToList();

			// Check that both lists have the same count and are not empty
			if (times.Count == 0 || values.Count == 0 || times.Count != values.Count)
			{
				return false;
			}

			return true;
		}
		catch
		{
			return false;
		}
	}

	static double CalculateBondPV(double maturityTime, double faceValue,
		List<double> couponTimes, List<double> couponAmounts,
		List<double> discountTimes, List<double> discountFactors)
	{
		double totalPV = 0;

		// Calculate PV for each coupon payment
		for (int i = 0; i < couponTimes.Count; i++)
		{
			double couponTime = couponTimes[i];
			double couponAmount = couponAmounts[i];

			// Find the appropriate discount factor
			double discountFactor = FindDiscountFactor(couponTime, discountTimes, discountFactors);

			// Add coupon PV to total
			totalPV += couponAmount * discountFactor;
		}

		// Add face value PV at maturity
		double maturityDiscountFactor = FindDiscountFactor(maturityTime, discountTimes, discountFactors);
		totalPV += faceValue * maturityDiscountFactor;

		return totalPV;
	}

	static double FindDiscountFactor(double targetTime, List<double> discountTimes,
		List<double> discountFactors)
	{
		// Find the greatest time that is less than or equal to the target time
		double selectedDiscountFactor = discountFactors[0]; // Default to first factor

		for (int i = 0; i < discountTimes.Count; i++)
		{
			if (discountTimes[i] <= targetTime)
			{
				selectedDiscountFactor = discountFactors[i];
			}
			else
			{
				// Since we've passed the target time, break
				break;
			}
		}

		return selectedDiscountFactor;
	}
}