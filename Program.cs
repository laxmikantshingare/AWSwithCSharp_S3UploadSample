// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
using System;


public class Program
{
    public static void Main(string[] args)
    {
        try
        { 
            

            Console.Title = "Lax_C#WithAWS";
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Hello from ConsoleWithAWS!");
            var region = RegionEndpoint.USEast1;

            Console.WriteLine("Your AWS Region as Below:");
            Console.WriteLine($"AWS Region: {region.SystemName}");

            

            Console.ReadLine();

            //chek if you want to upload a file to S3

            Console.WriteLine("Do you want to upload a file to AWS S3? (y/n)");
            var input = Console.ReadLine();
            if (input != null && input.ToLower() == "y")
            {
                UploadFileToAWSS3(args).GetAwaiter().GetResult();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Unhandled exception:");
            Console.WriteLine(ex.Message);
        }

       
    }

    static async Task UploadFileToAWSS3(string[] args)
    {
        string bucketName = "your-s3-bucket-name";
        string filePath = @"C:\Temp\sample.txt";
        string keyName = "sample.txt";

        try
        {
            var region = RegionEndpoint.USEast1; // change if needed
            using var s3Client = new AmazonS3Client(region);

            var transferUtility = new TransferUtility(s3Client);

            await transferUtility.UploadAsync(filePath, bucketName, keyName);

            Console.WriteLine("✅ File uploaded successfully to S3!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ Error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}