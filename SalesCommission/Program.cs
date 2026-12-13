string name = "Ayman Zakaria Saad";
int basicSalary = 8000;

int grossSales = 210000;
int returnedProducts = 6000;
int monthlySalesTarget = 120000;

bool isValid = false;
string errorMessage = "";

int netSales = grossSales - returnedProducts;
int targetAchievement = (netSales / monthlySalesTarget) * 100;
decimal commissionRate = 0;
decimal orginalCommission = 0;

// Commission rateChosen by target achievement:Rewards grow with results, so
// reaching and beating the target
// always pays more.
// Target achievementRate
// Below 50%0%
// 50% to less than 100%2%
// 100% to less than 150%5%
// 150% or above8%
// Original commission = net sales × rate.
// 1. Switch to feature/commission. It does not have the validation code: that's expected.
// 2. In CALCULATIONS: target achievement (rule 2). Commit: Calculate target achievement
// 3. Commission rate with if / else if and the original commission (rule 3). Commit: Apply commission tiers
// 4. Switch to <assignment-branch> and merge feature/commission into it. An editor may open for the merge message:
// save and close it.
// 5. Run: validation and commission now both work. Push <assignment-branch>.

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
Console.WriteLine($"Original Commission: {orginalCommission}");

if (isValid)
{


    Console.WriteLine($"Name: {name}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Returned products value cannot exceed gross sales.";
}
else if (monthlySalesTarget <= 0)
{
    isValid = false;
    errorMessage = "Monthly target must be greater than zero.";
}
else
{
    isValid = true;
}

    Console.WriteLine($"Error: {errorMessage}");


