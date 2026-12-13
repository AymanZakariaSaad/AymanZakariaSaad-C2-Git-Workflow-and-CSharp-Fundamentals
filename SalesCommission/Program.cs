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

    // ========== CALCULATIONS ==========
    int netSales = grossSales - returnedProducts;
    int targetAchievement = (netSales / monthlySalesTarget) * 100;
    int returnRate = (returnedProducts / grossSales) * 100;
    decimal commissionRate = 0;
    decimal orginalCommission = 0;
    int finalCommission = 0;
    int peenaltyRate = 0;

// ========== PENALTY RATE ==========
    if (returnRate > 10)
    {
        peenaltyRate = 5;
    }
    else if (returnRate > 5 && returnRate <= 10)
    {
        peenaltyRate = 3;
    }
    else if (returnRate <= 5)
    {
        peenaltyRate = 0;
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

    orginalCommission = netSales * commissionRate;

    // ========== REPORT ==================
    Console.WriteLine("========SALES REPORT========");
    Console.WriteLine($"Name: {name}");
    Console.WriteLine($"Basic Salary: {basicSalary}");
    Console.WriteLine($"Gross Sales: {grossSales}");
    Console.WriteLine($"Returned Products: {returnedProducts}");
    Console.WriteLine($"Net Sales: {netSales}");
    Console.WriteLine($"Target Achievement: {targetAchievement}%");
    
}
else
{

    Console.WriteLine($"Error: {errorMessage}");
}