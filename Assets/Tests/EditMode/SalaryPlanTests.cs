using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SalaryPlanTests
{
    private readonly List<Object> created = new List<Object>();

    [TearDown]
    public void Cleanup()
    {
        foreach (Object item in created)
        {
            Object.DestroyImmediate(item);
        }

        created.Clear();
    }

    private JobOffer Job(string title, int salary, int projects)
    {
        var job = ScriptableObject.CreateInstance<JobOffer>();
        job.title = title;
        job.salary = salary;
        job.requiredProjects = projects;
        created.Add(job);
        return job;
    }

    private static int Cost(JobOffer job)
    {
        return job.requiredProjects;
    }

    [Test]
    public void The_best_salary_uses_the_projects_in_the_smartest_way()
    {
        var small = Job("small", 4000, 1);
        var medium = Job("medium", 10000, 3);
        var big = Job("big", 17000, 5);
        var jobs = new List<JobOffer> { small, medium, big };

        Assert.AreEqual(0, SalaryPlan.BestSalary(jobs, Cost, 0));
        Assert.AreEqual(4000, SalaryPlan.BestSalary(jobs, Cost, 2));
        Assert.AreEqual(14000, SalaryPlan.BestSalary(jobs, Cost, 4)); // small + medium
        Assert.AreEqual(17000, SalaryPlan.BestSalary(jobs, Cost, 5)); // the big one beats small + medium
        Assert.AreEqual(21000, SalaryPlan.BestSalary(jobs, Cost, 6)); // small + big
        Assert.AreEqual(31000, SalaryPlan.BestSalary(jobs, Cost, 9)); // all three
    }

    [Test]
    public void The_goal_can_be_reached_only_with_enough_projects()
    {
        var jobs = new List<JobOffer> { Job("small", 4000, 1), Job("medium", 10000, 3) };

        Assert.IsTrue(SalaryPlan.CanReach(jobs, Cost, 4, 14000));
        Assert.IsFalse(SalaryPlan.CanReach(jobs, Cost, 3, 14000));
        Assert.IsTrue(SalaryPlan.CanReach(jobs, Cost, 0, 0), "A goal of nothing is always reached.");
        Assert.IsFalse(SalaryPlan.CanReach(new List<JobOffer>(), Cost, 10, 1));
    }

    [Test]
    public void Without_projects_in_mind_the_jobs_that_are_left_must_pay_enough()
    {
        var jobs = new List<JobOffer> { Job("a", 4000, 1), Job("b", 10000, 3) };

        Assert.IsTrue(SalaryPlan.CanEverReach(jobs, 14000));
        Assert.IsFalse(SalaryPlan.CanEverReach(jobs, 14001));
    }

    [Test]
    public void The_cheapest_group_needs_the_fewest_projects()
    {
        var qa = Job("qa", 4000, 1);
        var medium = Job("medium", 10000, 3);
        var big = Job("big", 17000, 5);
        var jobs = new List<JobOffer> { qa, medium, big };

        // 14000 is reached by qa + medium (4 projects) and by big (5 projects): the first one is cheaper.
        List<JobOffer> group = SalaryPlan.CheapestGroup(jobs, Cost, 14000);
        CollectionAssert.AreEquivalent(new[] { qa, medium }, group);

        // 17000: the big one alone (5 projects) is the cheapest group that pays that much.
        CollectionAssert.AreEquivalent(new[] { big }, SalaryPlan.CheapestGroup(jobs, Cost, 17000));
    }

    [Test]
    public void With_the_same_projects_the_group_with_fewer_jobs_wins()
    {
        var a = Job("a", 10000, 4);
        var b = Job("b", 5000, 2);
        var c = Job("c", 5000, 2);
        var jobs = new List<JobOffer> { b, c, a };

        CollectionAssert.AreEquivalent(new[] { a }, SalaryPlan.CheapestGroup(jobs, Cost, 10000));
    }

    [Test]
    public void No_group_gives_null()
    {
        var jobs = new List<JobOffer> { Job("a", 1000, 1) };

        Assert.IsNull(SalaryPlan.CheapestGroup(jobs, Cost, 5000));
    }
}
