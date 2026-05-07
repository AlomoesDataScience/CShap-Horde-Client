Hello!  This is just a VS project posted on the github. I was lazy, and did a lot of things really quickly. Feel free to refactor the code that is essentially just a really simple console wrapper for saving the data you send and recieve from Horde's rest API.
TL;DR, this entire project is intended to get forked and improved. Just go and be creative, this is the lightest weight stuff I could come up with in ~two days that fit my requirements. I can do better, for sure, I'm just gonna take a breather before I work further.
I also don't care about licensing. This is entirely just cause I needed something like this for a future project of mine, an MCP with a clean UI, kind of like silly tavern but what if it wasn't just a tavern, and I decided to do this part of the project for fun to see how far I'd get on it now. 
  
There's some dead code in there, and code that needs refactoring, but for 2 days of straight work, just focusing on minimum to get it to work?  I'm happy.
I'm also tired man, I'm dumping this and running. I literally finished the project, slept, got up, got food to make, made food, ate food, wrote this document, amd here we are. Obviously I'm gonna dump the source after I tweak some things, mainly I don't want my code for horde popping up on the net.

SUPPORTS

AI Horde, and I'm absolutely sure there's edge cases where it breaks, with the main one being the JSON text file for the horde set up being wrong... Feel free to fork for other capabilities, but currently you need to use Horde's V2 rest API.
I've dabbled with getting a server running for other stuff to ping it, but I honestly don't care right now. 

USAGE INSTRUCTIONS

-1. (Optional) Tweak.  This is intended for messing around with. You can edit any of the files in a text editor, or import into VS. Have fun, poke around, and break things.

0. Compile. Should be easy, this is just compiling C# code, google it. Download VS or other, import, and build a release or debugging copy. I'm not providing a release copy cause it's that easy to build.

1A. (also optional) Setup. You have some files external to the program. Those are for setup. Setup "currently" holds only the API key, by default set to 00000000 or anonymous, but eventually will have the various external addresses. Put your API key for horde in there.

Launch the program. The only file you cannot change when the program is running is the one that dumps API key to the program. 

You'll notice the program has a few different functions that are unlabeled but basically no UI at all, and absolutely no internal documentation. I literally got success, took a sleep, made lunch, wrote this doc, and then uploaded the program.
I'll do it later or have my brother do it. He's good at UI/X. 

1. (Optionally) Press M. This will generate a JSON file full of the current textgen models running on horde. 
Note: Workers are easy to implement for the future, but I'm tired man. I do this for a hobby, I have other life stuff to do, lol.

Press D.  This will dump the default info from generations to the the file generations, and create that file. Technically you can probably press G and go. 

2. Edit your generations file, and make all the info correct with how you want it to run. Default is what I used for Kobold AI lite. You need to put a specific model if you want it to do that stuff, which you find in the models text file that generates on M press. 
Funny thing, the names in the JSON, and consequently the generations class are what Horde's rest API takes, minus one problematic case, so if you want to use an alias, have fun, I'm not. It is pain having a generations class, generation class, and so on and so forth. 
Note II, BIG ONE prompt gets overridden on generation, just leave that blank in generations, and check if it dumps when you dump.  Edit prompt if you want to change the prompt. 

Eventually I'll have default load on start files, but for now, tough.
I'm thinking things like automatic file backups on changing stuff and reading your text files and changing the various class info directly in the console, along with writing to custom text file names and implementing a folder hierarchy system to clean things up. 

3. In the program, press U. This will dump the generations file to the generation class. I recommend making a back up of this file.

3A. After you make a back up of the file, I recommend pressing D, which will dump the settings of generations back to the the file. You can check to make sure everything dumped correctly. 
Not important, I think, but I probably screwed something up.

4. Edit your prompt how you want it to be. Note, this is a blank prompt, you have nothing for telling it anything whatsoever. 
I recommend you at least use [INSTRUCT] and [/INSTRUCT] to tell it it's recieving instructions, but you can find all the other nifty prompt stuff on the internet or by looking at model settings files for various templates on suggested stuff.
Most the default templates for system logic or RP logic is pretty poorly thought out, in my opinion, but I'll handle that when I handle it how I handle it. 

5. Press G for generate or go. 

Wait. Check output and status logs, and stuff.  Change prompt and settings (if you do remember update generations settings with U) or don't. Press G again. Check again, and repeat and such. G overwrites the status logs and appends just the text to the output log. This is temporary, and I'm gonna make this way better functionality later. 
                                                                            
6. Quit with Q or the big X in the top right.

FUTURE THOUGHTS

My eventual plans are to have you press a button, and then the AI will generate up to a specified amount of files of stuff on loop in a folder to be loaded as context whenever you feel like it, and possibly add to them or modify them as time goes, like a user def file, for defining the user's context and characters to define who's showed up in the RP, rather than having each character pressent all the time until manually edited. 
That should all be trivial with the set up if I just dump everything to the prompt file, then go. Expect it in like a few more days when I'm willing. I also gotta experiment with setting different context sizes, and seeing if stuff breaks from that or not, as context will ideally entirely be handled by this program.

I can even make a linked list of pregen prompts you can run or load/unload to the main prompt file, or just straight run, either by default or whatever you feel. Lot of potential with this for RP stuff, project management, loading worlds, and managing characters that show up and leave. 

I suspect the hardest stuff is having the program load old characters when mentioned, but I gotta do some science with that.
It's likely as easy as putting in prompt a formatted list of people you met with brief descriptions and then when they show up in output, you just put an indicator saying present next to them and dump their info into prompt. 
Obviously if they leave you change their status to just left, and update context for when they left as you go. IDK that seems like it'd be quite easy for modern horde AI to follow.

Maybe I do this real quick. I was gonna make my own UI engine from scratch for fun using just windows system components today off what gemini could teach me, but I'm actually gonna crank out a basic flow chart for this type of generation, and implement a basic character controller. Instruct controller will come after I do RP stuff, primarilly cause I can probably notice if a person is missing versus instructions being suboptimal. 
I'm also going to add a streaming read functionality, so user can quickly just have it dump outputs to console then allow you to type out a new response and send it at will for easier testing.

Also on the list is better error logging and handling. 

Yeah anyone who can use this will figure it out from here. I'm having issues fighting with GitHub. I give up. Have fun!
