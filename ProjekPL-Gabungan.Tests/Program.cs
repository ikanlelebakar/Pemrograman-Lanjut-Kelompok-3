using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace ProjekPL_Gabungan.Tests
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Console.WriteLine("=== CAFFEKU AUTOMATED TEST SUITE ===");
            Console.WriteLine("Thread ApartmentState: " + Thread.CurrentThread.GetApartmentState());
            Console.WriteLine();

            TestSuiteRunner runner = new TestSuiteRunner();
            try
            {
                DatabaseIntegrityTests.RunAll(runner);
                ServiceIntegrationTests.RunAll(runner);
                WinFormsSmokeRbacTests.RunAll(runner);
            }
            finally
            {
                TestDatabaseFixture.Cleanup();
            }

            int total = runner.Results.Count;
            int passed = runner.Results.Count(r => r.Passed);
            int failed = total - passed;

            Console.WriteLine();
            Console.WriteLine(string.Format("=== SUMMARY: {0}/{1} PASSED, {2} FAILED ===", passed, total, failed));

            return failed == 0 ? 0 : 1;
        }
    }
}
