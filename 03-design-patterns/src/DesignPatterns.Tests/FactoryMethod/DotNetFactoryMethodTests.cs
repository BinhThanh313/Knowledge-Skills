using System.Security.Cryptography;

namespace DesignPatterns.Tests.FactoryMethod;

/// <summary>Factory method có sẵn trong .NET.</summary>
public class DotNetFactoryMethodTests
{
    /// <summary>Client chỉ biết IEnumerable: mỗi collection tự tạo enumerator phù hợp.</summary>
    private static int Sum(IEnumerable<int> numbers)
    {
        var sum = 0;
        using var enumerator = numbers.GetEnumerator();
        while (enumerator.MoveNext()) sum += enumerator.Current;
        return sum;
    }

    [Fact]
    public void GetEnumerator_DifferentCollections_WorkWithSameClient()
    {
        Assert.Equal(6, Sum(new List<int> { 1, 2, 3 }));
        Assert.Equal(6, Sum(new LinkedList<int>([1, 2, 3])));
    }

    /// <summary>Client chỉ biết SymmetricAlgorithm: mỗi thuật toán tự tạo bộ mã hóa của mình.</summary>
    private static byte[] EncryptThenDecrypt(SymmetricAlgorithm algorithm, byte[] data)
    {
        using var encryptor = algorithm.CreateEncryptor();
        using var decryptor = algorithm.CreateDecryptor();
        var encrypted = encryptor.TransformFinalBlock(data, 0, data.Length);
        return decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
    }

    [Fact]
    public void CreateEncryptor_DifferentAlgorithms_WorkWithSameClient()
    {
        byte[] data = [1, 2, 3];
        using var aes = Aes.Create();
        using var tripleDes = TripleDES.Create();
        Assert.Equal(data, EncryptThenDecrypt(aes, data));
        Assert.Equal(data, EncryptThenDecrypt(tripleDes, data));
    }
}
