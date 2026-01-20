using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CSharp.Exercises;

public class JobRunner
{
    private readonly List<Action> _jobs;

    public JobRunner(IEnumerable<Action> jobs)
    {
        _jobs = jobs.ToList();
    }

	private int _jobsCompleted;
	public int JobsCompleted => Volatile.Read(ref _jobsCompleted);

	/**
     * Blocking call, which should complete when all jobs are complete.
     *
     * 1) In some cases, this method will block indefinitely. Why?
     * 2) Write the minimal amount of code to fix the issue, and therefore fix the failing test.
     * 3a) Improve the implementation to not use a busy wait to check if all jobs are complete. Also consider a
     *     non-blocking implementation. Tip, you can use Task.
     * 3b) Update the test accordingly to work with the new implementation.
     */


	//public void Run()
	//{
	//    foreach (var job in _jobs)
	//    {
	//        ThreadPool.QueueUserWorkItem(_ =>
	//        {
	//            job();
	//            JobsCompleted++;
	//            Console.WriteLine($"Completed {JobsCompleted} of {_jobs.Count} jobs");
	//        });
	//    }

	//    // Busy wait with sleep
	//    while (JobsCompleted < _jobs.Count)
	//    {
	//        Thread.Sleep(10);
	//    }
	//}

	//Thread safe approach using Interlocked
	public Task RunAsync()
	{
		// reset internal counter if needed
		Interlocked.Exchange(ref _jobsCompleted, 0);

		var tasks = _jobs.Select(job => Task.Run(() =>
		{
			try
			{
				job();
			}
			finally
			{
				var completed = Interlocked.Increment(ref _jobsCompleted);//Safely increments the _jobsCompleted counter across multiple threads
				Console.WriteLine($"Completed {completed} of {_jobs.Count} jobs");
			}
		})).ToArray();

		return Task.WhenAll(tasks);
	}

	public void Run()
	{
		RunAsync().GetAwaiter().GetResult();
	}

}

