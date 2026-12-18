# hesham-salah-sa-C2-Git-Workflow-and-CSharp-Fundamentals
Assignment repo for assignment/1-16 ([C2] Git Workflow and CSharp Fundamentals)
---
# Sales Commission

A C# console application that calculates employee sales commissions, return deductions, performance bonuses, and final monthly compensation.

## How to Run

**Prerequisites:** Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

1. Clone the repository:
   ```bash
   git clone <repository-url>
   ```
2. Navigate to the project directory:
   ```bash
   cd SalesCommission/SalesCommission
   ```
3. Run the application:
   ```bash
   dotnet run
   ```

### Correcting a Previous Commit Using Interactive Rebase

**Problem:**

After finishing Task 9, I noticed that I had forgotten to print the Performance Status in the report in Task 7. The original commit had already been pushed to GitHub.

**How I Solved It:**

Instead of creating another commit, I used interactive rebase to edit the original commit.

1. Created a backup branch.
2. Started an interactive rebase using `--rebase-merges` to preserve the merge history.
3. Changed `pick` to `edit` for the Task 7 commit.
4. Added the missing report line and used `git commit --amend --no-edit`.
5. Continued the rebase to apply the later commits again.

**Effect on Git History:**

The Task 7 commit received a new hash, and the later commits, including Tasks 8, also received new hashes. Earlier commits remained unchanged. I needed `git push --force-with-lease` to update the remote branch.

**Why I Chose This Approach:**

I was the only person working on this repository, and I had not opened a Pull Request yet. This allowed me to keep the correction inside the original commit.

I would avoid rewriting shared history when working with a team because it could affect other developers' work. In that situation, I would normally create a new corrective commit.