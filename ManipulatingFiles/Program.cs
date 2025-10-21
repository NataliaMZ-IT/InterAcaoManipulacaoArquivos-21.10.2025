// Manipulating Files with C#

string file = "example.txt";
string directoryPath = @"C:\Files\";
try {
    if (!Directory.Exists(directoryPath))
    {
        Directory.CreateDirectory(directoryPath);
    }
}
catch (Exception e){
    Console.WriteLine(e.StackTrace);
    Console.WriteLine(e.Message);
}

var filePath = Path.Combine(directoryPath, file);

StreamReader reader = new StreamReader(filePath);

using (reader)
{
    string content = reader.ReadToEnd();        // reads and stores the entire file in the variable
    Console.WriteLine(content);
    reader.Close();
}

StreamWriter writer = new StreamWriter(filePath, append: true);

writer.WriteLine("Here I appended a line in my file!");
writer.WriteLine("Here I appended a line again in my file!");
writer.Close();

StreamReader sr = new StreamReader(filePath);

using (sr)
{
    string content = sr.ReadToEnd();
    Console.WriteLine(content);
    sr.Close();
}