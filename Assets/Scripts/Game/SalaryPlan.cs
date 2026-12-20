using System;
using System.Collections.Generic;

// The arithmetic of the salary goal: which jobs can a player pay for with the projects he has, and what do they give?
// Every interview uses up the projects that the job needs, so a player with few projects has to choose between
// one big job and several small ones. This class knows nothing about scenes, so it can be tested without playing.
public static class SalaryPlan
{
    // The most salary that any group of these jobs can give, when the projects are enough for the whole group.
    public static int BestSalary(IReadOnlyList<JobOffer> jobs, Func<JobOffer, int> projectsNeeded, int projects)
    {
        int best = 0;
        int groups = 1 << jobs.Count;
        for (int mask = 1; mask < groups; mask++)
        {
            int cost = 0;
            int salary = 0;
            Sum(jobs, projectsNeeded, mask, ref cost, ref salary);
            if (cost <= projects && salary > best)
            {
                best = salary;
            }
        }

        return best;
    }

    // True when some group of the jobs fits into the projects and gives at least "salaryNeeded".
    public static bool CanReach(IReadOnlyList<JobOffer> jobs, Func<JobOffer, int> projectsNeeded, int projects, int salaryNeeded)
    {
        return salaryNeeded <= 0 || BestSalary(jobs, projectsNeeded, projects) >= salaryNeeded;
    }

    // True when the salaries of all the jobs together are enough, whatever the projects are.
    public static bool CanEverReach(IReadOnlyList<JobOffer> jobs, int salaryNeeded)
    {
        int total = 0;
        foreach (JobOffer job in jobs)
        {
            total += job.salary;
        }

        return total >= salaryNeeded;
    }

    // The group of jobs that reaches the salary with the fewest projects (and then with the fewest jobs).
    // Null when no group reaches it. A bot uses this to decide what to work for.
    public static List<JobOffer> CheapestGroup(IReadOnlyList<JobOffer> jobs, Func<JobOffer, int> projectsNeeded, int salaryNeeded)
    {
        int bestMask = 0;
        int bestCost = int.MaxValue;
        int bestCount = int.MaxValue;
        int groups = 1 << jobs.Count;
        for (int mask = 1; mask < groups; mask++)
        {
            int cost = 0;
            int salary = 0;
            Sum(jobs, projectsNeeded, mask, ref cost, ref salary);
            if (salary < salaryNeeded)
            {
                continue;
            }

            int count = CountBits(mask);
            if (cost < bestCost || (cost == bestCost && count < bestCount))
            {
                bestMask = mask;
                bestCost = cost;
                bestCount = count;
            }
        }

        if (bestMask == 0)
        {
            return null;
        }

        var group = new List<JobOffer>();
        for (int i = 0; i < jobs.Count; i++)
        {
            if ((bestMask & (1 << i)) != 0)
            {
                group.Add(jobs[i]);
            }
        }

        return group;
    }

    private static void Sum(IReadOnlyList<JobOffer> jobs, Func<JobOffer, int> projectsNeeded, int mask, ref int cost, ref int salary)
    {
        for (int i = 0; i < jobs.Count; i++)
        {
            if ((mask & (1 << i)) != 0)
            {
                cost += projectsNeeded(jobs[i]);
                salary += jobs[i].salary;
            }
        }
    }

    private static int CountBits(int value)
    {
        int count = 0;
        while (value != 0)
        {
            count += value & 1;
            value >>= 1;
        }

        return count;
    }
}
