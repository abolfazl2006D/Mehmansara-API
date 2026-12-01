Console.Write("Enter admin password: ");

string password = Console.ReadLine() ?? "";

if (string.IsNullOrWhiteSpace(password) || password.Length < 12)
{
    Console.WriteLine("Password must be at least 12 characters.");
    return;
}

string hash = BCrypt.Net.BCrypt.HashPassword(password);

Console.WriteLine();
Console.WriteLine("Generated BCrypt Hash:");
Console.WriteLine(hash);