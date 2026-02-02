# BondPricing TASK

# Bond Pricing Exercise

## Background

When a bond is first issued, the face value of the bond is transferred from the investor to the issuer and the bond is transferred to the investor. Hence the issuer borrows money from the investor and the investor holds an "IOU" from the issuer. Over the lifetime of a bond, the issuer pays the investor a series of interest payments known as coupons. The value of the coupons and the time until their payment is known as the coupon schedule. At the maturity of the bond, the issuer repays the investor the face value of the bond.

At any point between issuance and maturity the value of the bond can be calculated by summing the remaining coupons and the face value of the bond. However, because these cash-flows (coupons and face value) occur in the future, they must be discounted to give their present value (PV). The process of discounting involves multiplying a future cash flow by a discount factor. A discount curve is a list of times and discount factors. The discount factor to use is chosen from the discount curve by selecting the **greatest time that is less than or equal to** the time until the cash flow to discount.

## Objective

Write code to calculate the PV of a bond.

In our world, data is messy, so you should check the inputs to ensure they are valid.

## Example

Given a bond with the following characteristics and the following discount curve:

### Maturity / Face Value

| Years until maturity | Face value |
|---------------------|------------|
| 5                   | 10000      |

### Coupon Schedule

| Years until coupon payment | Coupon amount |
|---------------------------|---------------|
| 0.5                       | 250           |
| 1                         | 250           |
| 1.5                       | 250           |
| 2                         | 250           |
| 2.5                       | 250           |
| 3                         | 250           |
| 3.5                       | 250           |
| 4                         | 250           |
| 4.5                       | 250           |
| 5                         | 250           |

### Discount Curve

| Years until cash flow | Discount factor |
|----------------------|-----------------|
| 0                    | 1               |
| 1                    | 0.95            |
| 2                    | 0.91            |
| 3                    | 0.87            |
| 4                    | 0.83            |
| 5                    | 0.8             |

## Pricing Example

The present value of the bond is calculated as follows:

| Cash flow | Discount factor | Cash flow PV |
|-----------|-----------------|--------------|
| 250       | 1               | 250          |
| 250       | 0.95            | 237.5        |
| 250       | 0.95            | 237.5        |
| 250       | 0.91            | 227.5        |
| 250       | 0.91            | 227.5        |
| 250       | 0.87            | 217.5        |
| 250       | 0.87            | 217.5        |
| 250       | 0.83            | 207.5        |
| 250       | 0.83            | 207.5        |
| 250       | 0.8             | 200          |
| 10000     | 0.8             | 8000         |
| **Bond PV** |               | **10230**    |

## Function Description

Complete the function pricing in the editor below. The function should calculate the PV of a bond as described above or output an error message when the input data is invalid as described below.

The function should read input from STDIN. The input format is detailed below.

The function should write results to STDOUT. When the calculation is successful, the PV of the bond should be written to STDOUT. The amount should be **rounded to two decimal places, which should always be output**. 

When the input data is invalid, one of the following three errors should be output to indicate which part of the input is invalid:

- `Invalid Maturity / Face Value`
- `Invalid Coupon Schedule`
- `Invalid Discount Curve`

## Input Format

Each line of the input contains the following data:

1. The number of years until the bond's maturity
2. The face value of the bond
3. A comma separated list of the time in years until a coupon payment
4. A comma separated list of the amount of a coupon payment
5. A comma separated list of the time in years for a discount factor
6. A comma separated list of the discount factor

The data in lines 1-2 correspond to the data in the Face Value table in the example above.

The data in lines 3-4 correspond to the data in the Coupon Schedule table in the example above.

The data in lines 5-6 correspond to the data in the Discount Curve table in the example above.

**You will always get six lines of input.**

## Sample Test Cases

### Test Case 1: Successful Pricing

**Input:**
```
5
10000
0.5,1,1.5,2,2.5,3,3.5,4,4.5,5
250,250,250,250,250,250,250,250,250,250
0,1,2,3,4,5
1,0.95,0.91,0.87,0.83,0.8
```

**Output:**
```
10230.00
```

**Explanation:**  
A successful bond pricing example - the PV of the bond is 10230.00

### Test Case 2: Invalid Maturity / Face Value

**Input:**
```
5

0.5,1,1.5,2,2.5,3,3.5,4,4.5,5
250,250,250,250,250,250,250,250,250,250
0,1,2,3,4,5
1,0.95,0.91,0.87,0.83,0.8
```

**Output:**
```
Invalid Maturity / Face Value
```

**Explanation:**  
An example of a correctly implemented input check - the face value is missing.

## Solution Approach

1. **Read and validate all 6 lines of input**
2. **Validate Maturity / Face Value**: Check if both values exist and are valid numbers
3. **Validate Coupon Schedule**: Check if both lists exist, have equal length, and are not empty
4. **Validate Discount Curve**: Check if both lists exist, have equal length, and are not empty
5. **Calculate PV**:
   - For each coupon payment:
     - Find the appropriate discount factor (greatest time ≤ coupon time)
     - Multiply coupon amount by discount factor
     - Add to total PV
   - For face value at maturity:
     - Find the appropriate discount factor at maturity time
     - Multiply face value by discount factor
     - Add to total PV
6. **Output the result formatted to 2 decimal places**

## Key Algorithm: Finding Discount Factor

For a given cash flow time, find the discount factor by selecting the **greatest time in the discount curve that is less than or equal to** the cash flow time.

Example:
- Cash flow at time 1.5
- Discount curve times: 0, 1, 2, 3, 4, 5
- Greatest time ≤ 1.5 is 1
- Use the discount factor corresponding to time 1 (which is 0.95)
