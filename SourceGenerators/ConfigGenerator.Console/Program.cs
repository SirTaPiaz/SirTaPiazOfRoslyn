Console.WriteLine($"Fetching from {MyBlogClient.BaseUrl}");
Console.WriteLine(await MyBlogClient.FetchAsync());
