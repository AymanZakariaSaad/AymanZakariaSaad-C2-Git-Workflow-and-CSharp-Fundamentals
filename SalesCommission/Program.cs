string name = "Ayman Zakaria Saad";
int basicSalary = 6000;

int grossSales = 210000;
int returnedProducts = 6000;
int monthlySalesTarget = 120000;

bool isValid = true;
string errorMessage = "";

int netSales = grossSales - returnedProducts;
int targetAchievement = (netSales / monthlySalesTarget) * 100;

// 1. Switch to feature/commission. It does not have the validation code: that's expected.
// 2. In CALCULATIONS: target achievement (rule 2). Commit: Calculate target achievement
// 3. Commission rate with if / else if and the original commission (rule 3). Commit: Apply commission tiers
// 4. Switch to <assignment-branch> and merge feature/commission into it. An editor may open for the merge message:
// save and close it.
// 5. Run: validation and commission now both work. Push <assignment-branch>.

if (isValid)
{


    Console.WriteLine($"Name: {name}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else
{
    Console.WriteLine($"Error: {errorMessage}");
}
