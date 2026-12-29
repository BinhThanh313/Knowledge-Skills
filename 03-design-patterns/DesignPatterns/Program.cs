using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Có thể chọn bài ở menu hoặc truyền số bài từ dòng lệnh.
string? choice;
if (args.Length == 0)
{
    Console.WriteLine("10 DESIGN PATTERN • C#");
    Console.WriteLine("01  Strategy         Tính phí giao hàng");
    Console.WriteLine("02  Adapter          Đọc nhiệt độ từ cảm biến cũ");
    Console.WriteLine("03  Decorator        Thêm tùy chọn cho cà phê");
    Console.WriteLine("04  Builder          Soạn một đề kiểm tra");
    Console.WriteLine("05  Factory Method   Chọn kênh gửi thông báo");
    Console.WriteLine("06  Observer         Báo khi có bài học mới");
    Console.WriteLine("07  Command          Đổi tên và hoàn tác");
    Console.WriteLine("08  Composite        Tính thời lượng khóa học");
    Console.WriteLine("09  Iterator         Lật thẻ ôn tập theo thứ tự");
    Console.WriteLine("10  Template Method  Chấm bài theo quy trình chung");
    Console.Write("Chọn bài từ 1 đến 10 rồi nhấn Enter > ");
    choice = Console.ReadLine();
}
else
{
    choice = args[0];
}

int.TryParse(choice, out int number);
switch (number)
{
    case 1:
        Show(DesignPatterns.Strategy.Example.Run(), DesignPatterns.Strategy.InDotNet.Run());
        break;
    case 2:
        Show(DesignPatterns.Adapter.Example.Run(), DesignPatterns.Adapter.InDotNet.Run());
        break;
    case 3:
        Show(DesignPatterns.Decorator.Example.Run(), DesignPatterns.Decorator.InDotNet.Run());
        break;
    case 4:
        Show(DesignPatterns.Builder.Example.Run(), DesignPatterns.Builder.InDotNet.Run());
        break;
    case 5:
        Show(DesignPatterns.FactoryMethod.Example.Run(), DesignPatterns.FactoryMethod.InDotNet.Run());
        break;
    case 6:
        Show(DesignPatterns.Observer.Example.Run(), DesignPatterns.Observer.InDotNet.Run());
        break;
    case 7:
        Show(DesignPatterns.Command.Example.Run(), DesignPatterns.Command.InDotNet.Run());
        break;
    case 8:
        Show(DesignPatterns.Composite.Example.Run(), DesignPatterns.Composite.InDotNet.Run());
        break;
    case 9:
        Show(DesignPatterns.Iterator.Example.Run(), DesignPatterns.Iterator.InDotNet.Run());
        break;
    case 10:
        Show(DesignPatterns.TemplateMethod.Example.Run(), DesignPatterns.TemplateMethod.InDotNet.Run());
        break;
    default:
        Console.WriteLine("Hãy chọn một số từ 1 đến 10.");
        Environment.ExitCode = 1;
        break;
}

static void Show(string example, string framework)
{
    Console.WriteLine($"Ví dụ     | {example}");
    Console.WriteLine($".NET      | {framework}");
}
