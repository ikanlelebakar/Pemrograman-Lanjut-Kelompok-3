using System;
using System.Collections.Generic;

namespace ProjekPL_Gabungan.Tests
{
    public class TestAssertionException : Exception
    {
        public TestAssertionException(string message) : base(message) { }
    }

    public class TestCaseResult
    {
        public string Id { get; set; }
        public string Layer { get; set; }
        public string Modul { get; set; }
        public string Skenario { get; set; }
        public string Expected { get; set; }
        public string Actual { get; set; }
        public bool Passed { get; set; }
    }

    public static class AssertEx
    {
        public static void IsTrue(bool condition, string message)
        {
            if (!condition)
            {
                throw new TestAssertionException("Expected: true | Actual: false (" + message + ")");
            }
        }

        public static void IsFalse(bool condition, string message)
        {
            if (condition)
            {
                throw new TestAssertionException("Expected: false | Actual: true (" + message + ")");
            }
        }

        public static void AreEqual<T>(T expected, T actual, string label)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new TestAssertionException(string.Format(
                    "{0} -> Expected: '{1}' | Actual: '{2}'", label, expected, actual));
            }
        }

        public static void AreClose(double expected, double actual, double tolerance, string label)
        {
            if (Math.Abs(expected - actual) > tolerance)
            {
                throw new TestAssertionException(string.Format(
                    "{0} -> Expected: {1} | Actual: {2}", label, expected, actual));
            }
        }

        public static void IsNotNull(object obj, string label)
        {
            if (obj == null)
            {
                throw new TestAssertionException(label + " -> Expected: not null | Actual: null");
            }
        }

        public static void IsNull(object obj, string label)
        {
            if (obj != null)
            {
                throw new TestAssertionException(label + " -> Expected: null | Actual: " + obj);
            }
        }

        public static TException Throws<TException>(Action action, string label) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException ex)
            {
                return ex;
            }
            catch (Exception ex)
            {
                throw new TestAssertionException(string.Format(
                    "{0} -> Expected exception: {1} | Actual exception: {2} ({3})",
                    label, typeof(TException).Name, ex.GetType().Name, ex.Message));
            }

            throw new TestAssertionException(string.Format(
                "{0} -> Expected exception: {1} | Actual: no exception thrown",
                label, typeof(TException).Name));
        }
    }

    public class TestSuiteRunner
    {
        public List<TestCaseResult> Results { get; private set; }

        public TestSuiteRunner()
        {
            Results = new List<TestCaseResult>();
        }

        public void Run(string id, string layer, string modul, string skenario, string expected, Func<string> testBody)
        {
            TestCaseResult res = new TestCaseResult
            {
                Id = id,
                Layer = layer,
                Modul = modul,
                Skenario = skenario,
                Expected = expected
            };

            try
            {
                res.Actual = testBody();
                res.Passed = true;
            }
            catch (Exception ex)
            {
                res.Passed = false;
                res.Actual = "FAIL: " + ex.Message;
            }

            Results.Add(res);
            string tag = res.Passed ? "[PASS]" : "[FAIL]";
            Console.WriteLine(string.Format("{0} {1} | {2} | {3}", tag, res.Id, res.Modul, res.Actual));
        }
    }
}
