Console.WriteLine($"Fetching from {ShahabBlogClient.BaseUrl}");
Console.WriteLine(await ShahabBlogClient.FetchAsync());
