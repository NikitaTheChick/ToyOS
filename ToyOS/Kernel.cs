using Cosmos.HAL.BlockDevice.Registers;
using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Sys = Cosmos.System;
using Cosmos.System.FileSystem.VFS;
using Cosmos.System.FileSystem;
using System.IO.Enumeration;

namespace ToyOS
{
    public class Kernel : Sys.Kernel
    {
        Sys.FileSystem.CosmosVFS filesys = new Sys.FileSystem.CosmosVFS();

        protected override void BeforeRun()
        {
            Sys.FileSystem.VFS.VFSManager.RegisterVFS(filesys);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("ToyOS booted successfully. Type a line of text to get it echoed back.");
        }

        protected override void Run()
        {
            while (true)
            {
                Console.WriteLine("default@ToyOS");
                string cmd = Console.ReadLine();
                var available_space = filesys.GetAvailableFreeSpace(@"0:\");
                switch (cmd)
                {
                    case "hello":
                        {
                            Console.WriteLine("Sup, User Baby! Thanks for using this here OS");
                            break;
                        }
                    case "about":
                        {
                            Console.WriteLine("ToyOS 1.0 - Created by NikitaTheChick");
                            break;
                        }
                    case "closing_time":
                        {
                            Console.WriteLine("Aight! Closing up shop for the night!");
                            Sys.Power.Shutdown();
                            break;
                        }
                    case "refresh":
                        {
                            Console.WriteLine("Just wiping off the counter real quick");
                            Sys.Power.Reboot();
                            break;
                        }
                    case "space":
                        {
                            Console.WriteLine("Here's how much space you got, fam. In BYTES!");
                            Console.WriteLine(available_space);
                            break;
                        }
                    case "dir":
                        {
                            Console.WriteLine("Whatchu wanna name your directory, ho?");
                            var dirName = Console.ReadLine();
                            try
                            {
                                Directory.CreateDirectory(@$"0:\{dirName}\");
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }
                            break;
                        }
                    case "dirlist":
                        {
                            Console.WriteLine("Here ya directories, bitch");
                            var dirList = Directory.GetDirectories(@"0:\");
                            foreach (var directory in dirList)
                            {
                                Console.WriteLine(directory);
                            }
                            break;
                        }
                    case "filelist":
                        {
                            var dirList = Directory.GetFiles(@"0:\");
                            try
                            {
                                foreach (var file in dirList)
                                {
                                    var content = File.ReadAllText(file);

                                    Console.WriteLine(file);
                                    Console.WriteLine("File Size: " + content.Length);
                                }
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }
                            break;
                        }
                    case "create":
                        {
                            Console.WriteLine("Name ya file, ho!");
                            var fileName = Console.ReadLine();
                            try
                            {
                                var fileStream = File.Create($@"0:\{fileName}.txt");
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }
                            break;
                        }
                    case "new":
                        {
                            Console.WriteLine("Name ya file, ho!");
                            var fileName = Console.ReadLine();
                            Console.WriteLine("Type!:");
                            var fileText = Console.ReadLine();
                            try
                            {
                                File.Create($@"0:\{fileName}.txt");
                                File.WriteAllText($@"0:\{fileName}.txt", $"{fileText}");
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine(e.ToString());
                            }
                            break;
                        }
                    case "read":
                        {
                            Console.WriteLine("Aight. Which file we reading, ho?");
                            var fileToRead = Console.ReadLine();
                            try
                            {
                                Console.WriteLine(File.ReadAllText($@"0:\{fileToRead}.txt"));
                            }
                            catch (Exception e)
                            {
                                Console.Write( e.ToString() );
                            }
                            break;
                        }
                    case "del":
                        {
                            Console.WriteLine("Whatcha wanna delete fam?");
                            var thingName = Console.ReadLine();
                            try
                            {
                                File.Delete($@"0:\{thingName}.txt");
                                Directory.Delete($@"0:\{thingName}\");
                            }
                            catch (Exception e)
                            {
                                Console.Write( e.ToString() );
                            }
                            break;
                        }
                    case "help":
                        {
                            Console.WriteLine("hello - A simple greeting to demonstrate OS functionality");
                            Console.WriteLine("about - Displays OS in");
                            Console.WriteLine("refresh - Reboots OS");
                            Console.WriteLine("closing_time - Shuts down OS");
                            Console.WriteLine("space - Displays available memory space in bytes");
                            Console.WriteLine("dir - Creates a directory of specified name at root");
                            Console.WriteLine("dirlist - Lists all directories at root");
                            Console.WriteLine("create - Creates an empty txt file at root");
                            Console.WriteLine("new - Creates an empty txt file at root and writes whatchu want to it");
                            Console.WriteLine("del - Deletes specified file or directory");
                            Console.WriteLine("filelist - Lists all files at root directory");
                            Console.WriteLine("read - Reads content of specified txt file");
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Bitch, that ain't a command");
                            cmd = null;
                            break;
                        }
                }
            }
        }
    }
}
