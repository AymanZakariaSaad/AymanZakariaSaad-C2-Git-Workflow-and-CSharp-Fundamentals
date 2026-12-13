// ========== EMPLOYEE DATA ==========
string name = "Mona Adel";
int basicSalary = 8000;
int grossSales = 210000;
int returnedProducts = 6000;
int monthlySalesTarget = 120000;

// ========== VALIDATION ==========
bool isValid = false;
string errorMessage = "";

if (basicSalary < 0)
{
    errorMessage = "Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    errorMessage = "Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    errorMessage = "Returned products value cannot exceed gross sales.";
}
else if (monthlySalesTarget <= 0)
{
    errorMessage = "Monthly target must be greater than zero.";
}
else
{
    isValid = true;
}


if (isValid)
{

    // Performance bonus2,000 EGP when both: achievement is at least 150% AND
    // return rate is 5% or less. Otherwise 0.
    // ========== CALCULATIONS ==========
    int netSales = grossSales - returnedProducts;
    decimal targetAchievement = (netSales / (decimal)monthlySalesTarget) * 100;
    decimal returnRate = (returnedProducts / (decimal)grossSales) * 100;
    decimal commissionRate = 0;
    decimal orginalCommission = 0;
    decimal finalCommission = 0;
    decimal peenaltyRate = 0;
    string performanceStatus = "";

    if (grossSales > 0)
    {
        returnRate = (returnedProducts * 100) / grossSales;
    }

    int performanceBonus = 0;
    decimal finalCompensation = 0;
    // ========== PENALTY RATE ==========
    if (returnRate > 10)
    {
        peenaltyRate = 0.5m;
    }

    // ========== PERFORMANCE BONUS ==========
    if (targetAchievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 3000;
    }

    // ========== COMMISSION RATE ==========
    if (targetAchievement < 50)
    {
        commissionRate = 0;
    }
    else if (targetAchievement >= 50 && targetAchievement < 100)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievement >= 100 && targetAchievement < 150)
    {
        commissionRate = 0.05m;
    }
    else if (targetAchievement >= 150)
    {
        commissionRate = 0.08m;
    }

    
    // ========== PERFORMANCE STATUS ==========
if (targetAchievement >= 150)
{
    performanceStatus = "Outstanding";
}
else if (targetAchievement >= 100 && targetAchievement < 150)
{
    performanceStatus = "Target Achieved";
}
else if (targetAchievement >= 50 && targetAchievement < 100)
{
    performanceStatus = "Below Target";
}
else
{
    performanceStatus = "Needs Improvement";
}

    orginalCommission = netSales * commissionRate;
    finalCommission = orginalCommission - (orginalCommission * peenaltyRate);
    finalCompensation = finalCommission + basicSalary + performanceBonus;


    // ========== REPORT ==================
    Console.WriteLine("========== MONTHLY SALES COMPENSATION REPORT ==========");
    Console.WriteLine($"Name: {name}");
    Console.WriteLine($"Basic Salary: {basicSalary}");
    Console.WriteLine($"Gross Sales: {grossSales}");
    Console.WriteLine($"Returned Products: {returnedProducts}");
    Console.WriteLine($"Net Sales: {netSales}");
    Console.WriteLine($"Target Achievement: {targetAchievement}%");
    Console.WriteLine($"Return Rate: {returnRate}%");
    Console.WriteLine($"Commission Rate: {commissionRate * 100}%");
    Console.WriteLine($"Original Commission: {orginalCommission}");
    Console.WriteLine($"Deduction: {peenaltyRate * 100}%");
    Console.WriteLine($"Final Commission: {finalCommission}");
    Console.WriteLine($"Performance Bonus: {performanceBonus}");
    Console.WriteLine($"Final Compensation = {finalCompensation}");
    Console.WriteLine($"Performance Status: {performanceStatus}");

}
else
{

    Console.WriteLine($"Error: {errorMessage}");
}