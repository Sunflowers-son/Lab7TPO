using Po_1;
using System.Linq;
namespace Po_1;

[TestClass]
public sealed class TestSorti
{

    [TestMethod]
    public void TestMas()
    {
        int[] input = { 5, 1, 4, 2, 8 };
        int[] expected = { 1, 2, 4, 5, 8 };
        int[] result = Testi.Sortirovka(input);
        CollectionAssert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Odno()
    {
        int[] input = { 42 };
        int[] expected = { 42 };

        int[] result = Testi.Sortirovka(input);

        CollectionAssert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void Pusto()
    {
        int[] input = {1 };
        int[] expected = { };

        int[] result = Testi.Sortirovka(input);

        CollectionAssert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public void Povtor()
    {
        int[] input = { 3, 1, 3, 2, 1 };
        int[] expected = { 1, 1, 2, 3, 3};

        int[] result = Testi.Sortirovka(input);

        CollectionAssert.AreEqual(expected, result);
    }
    [TestMethod]
    public void SortedMas()
    {
        int[] input = { 1, 2, 3, 4, 5 };
        int[] expected = { 1, 2, 3, 4, 5 };

        int[] result = Testi.Sortirovka(input);

        CollectionAssert.AreEqual(expected, result);
    }
}

[TestClass]
public sealed class TestPali
{
    [TestMethod]
    public void Palindrom()
    {
        string input = "Шалаш";
        bool result = Testi.Pali(input);

        Assert.IsTrue(result);
    }
    [TestMethod]
    public void Pusto()
    {
        string input = "";
        bool result = Testi.Pali(input);

        Assert.IsTrue(result);
    }
    [TestMethod]
    public void NePalindrom()
    {
        string input = "Arab";
        bool result = Testi.Pali(input);

        Assert.IsFalse(result);
    }
    [TestMethod]
    public void Chisla()
    {
        string input = "66a2a2a66";
        bool result = Testi.Pali(input);

        Assert.IsTrue(result);
    }
}

[TestClass]
public sealed class TestFactorial
{
    [TestMethod]
    public void Nol()
    {
        int input = 0;
        long expected = 1;
        long result = Testi.Factorial(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Odin()
    {
        int input = 1;
        long expected = 1;
        long result = Testi.Factorial(input);
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void Fact()
    {
        int input = 6;
        long expected = 720;
        long result = Testi.Factorial(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    [ExpectedException(typeof(System.ArgumentException))]
    public void Iskl()
    {
        Testi.Factorial(-5);
    }
}

[TestClass]
public sealed class TestFibo
{
    [TestMethod]
    public void Nol()
    {
        int input = 0;
        long expected = 0;
        long result = Testi.Fibo(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Odin()
    {
        int input = 1;
        long expected = 1;
        long result = Testi.Fibo(input);
        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void Fact()
    {
        int input = 10;
        long expected = 55;
        long result = Testi.Fibo(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void LongFact()
    {
        int input = 47;
        long expected = 2971215073;
        long result = Testi.Fibo(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    [ExpectedException(typeof(System.ArgumentException))]
    public void Iskl()
    {
        Testi.Fibo(-5);
    }  
}

[TestClass]
public sealed class TestFind
{
    [TestMethod]
    public void Nol()
    {
        string trueadam ="lol";
        string sub3 ="";
        int expected = 0;
        long result = Testi.Find(trueadam,sub3);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Menshe()
    {
        string trueadam = "lol";
        string sub3 = "lololo";
        int expected = -1;
        long result = Testi.Find(trueadam, sub3);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Norm()
    {
        string trueadam = "Mj lol kol";
        string sub3 = "lol";
        int expected = 3;
        long result = Testi.Find(trueadam, sub3);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void NormFirst()
    {
        string trueadam = "Mj lol kol";
        string sub3 = "Mj";
        int expected = 0;
        long result = Testi.Find(trueadam, sub3);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void IsklTrueadam()
    {
        Assert.ThrowsException<System.ArgumentNullException>(() => Testi.Find(null, "test"));
    }
    [TestMethod]
    public void IsklSub3()
    {
        Assert.ThrowsException<System.ArgumentNullException>(() => Testi.Find("test", null));
    }

}

[TestClass]
public sealed class TestProst
{
    [TestMethod]
    public void Pri1()
    {
        int input = 1;
        bool result = Testi.Prost(input);
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void Pri0()
    {
        int input = 0;
        bool result = Testi.Prost(input);
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void Menshe0()
    {
        int input = -1;
        bool result = Testi.Prost(input);
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void Ravno2()
    {
        int input = 2;

        bool result = Testi.Prost(input);

        Assert.IsTrue(result);
    }
    public void RylaProst()
    {
        int input = 7;

        bool result = Testi.Prost(input);

        Assert.IsTrue(result);
    }
    [TestMethod]
    public void Chet()
    {
        int input = 100;

        bool result = Testi.Prost(input);

        Assert.IsFalse(result);
    }
    [TestMethod]
    public void SostavNechet()
    {
        int input = 15;
        bool result = Testi.Prost(input);
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void ProstVKvadrate()
    {
        int input = 49;

        bool result = Testi.Prost(input);

        Assert.IsFalse(result);
    }

}

[TestClass]
public sealed class TestReverse
{
    [TestMethod]
    public void Plus()
    {
        int input = 123;
        int expected = 321;
        int result = Testi.Reverse(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Minus()
    {
        int input =-120;
        int expected = -21;
        int result = Testi.Reverse(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void NulBack()
    {
        int input = 100;
        int expected = 1;
        int result = Testi.Reverse(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void More()
    {
        int input = 1534236469;
        int expected = 0;
        int result = Testi.Reverse(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Less()
    {
        int input = -2147483648;
        int expected = 0;
        int result = Testi.Reverse(input);
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Palin()
    {
        int input = 12321;
        int expected = 12321;
        int result = Testi.Reverse(input);
        Assert.AreEqual(expected, result);
    }
}

[TestClass]
public sealed class TestRoman
{
    [TestMethod]
    public void RomanNul()
    {
        Assert.ThrowsException<System.ArgumentException>(() => Testi.Roman(0));
    }
    [TestMethod]
    public void RomanMinus()
    {
        Assert.ThrowsException<System.ArgumentException>(() => Testi.Roman(-5));
    }
    [TestMethod]
    public void MoreRoman()
    {
        Assert.ThrowsException<System.ArgumentException>(() => Testi.Roman(4000));
    }
    [TestMethod]
    public void ProstRoman()
    {
        int input = 5;
        string expected = "V";

        string result = Testi.Roman(input);

        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void RomanVishet()
    {
        int input = 4;
        string expected = "IV";

        string result = Testi.Roman(input);

        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void PrimerSBolshim()
    {
        int input = 1994;
        string expected = "MCMXCIV";

        string result = Testi.Roman(input);

        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void Longest()
    {
        int input = 3888;
        string expected = "MMMDCCCLXXXVIII";

        string result = Testi.Roman(input);

        Assert.AreEqual(expected, result);
    }
}