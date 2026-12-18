# AlterForm 
## Self-hostable furry art gallery web app

Tired of every new furry site having shitty moderation? Me too. So here's my solution. I'm building this FOSS web app that is designed to be super easy to deploy, containerized and all that fun stuff. I'm not quite there yet. I host a flagship instance that will pretty much have the same rules as FA. Federation is down the line. Think Jellyfin, complete with an e621 compatible endpoint and tagging system. 

## Censorship and Privacy

The internet has become increasingly hostile to artistic expression and privacy. AlterForm removes the need for a centralized platform or service for creators to sell and share their work thereby reducing the attack surface that adversarial purity lobbies can target to censor creators.
No more payment processors. No more spinal charts. You host, you moderate.

## I need your help
This is a free and open source project under AGPL 3.0 and I really could use some help on the visual assets. I would love nothing more than to see the folks in this community take this project and run with it. clone it, add features, fix bugs. I would like it to grow beyond me. I'm not in this for money. I just want to break the furry platform curse and I don't think any single monolithic instance is conducive to that end. 

## No, I'm not using AI
I tried "vibe-coding" with a previous version I prototyped and it didn't really work out. Part of that was due to misplaced priorities. The codebase felt over-scaled and full of redundant concurrency checks, hacky css tricks and ORM abuse that I just couldn't deal with it and so I'm starting over and writing the whole thing by hand. I can go through this entire program line-by-line and translate it to plain english if it makes you feel better. THat being said, I do occaisonally consult the orb for reviews, SAST/DAST, bug fixes and troubleshooting which is standard industry practice. In my personal experience, the result is much better when AI reviews my work than when the shoe is flipped.


# The Stack

 1. C# / dotnet 11
 2. Blazor WASM
 3. Radzen.Blazor
 4. Entity Framework
 5. PostgreSQL
 6. AspNetCore.Identity

# Where I'm at
Still trying to manually recreate some of the witchcraft that Claude was able to pull off in the first draft of this project. Specifically the comprehensive tagging system with efficient queries.
And the collapsable sidebar that renders in client-side WASM without a clunky redraw.


# Deploying AlterForm
TODO: create a `DOCKERFILE` and an example `docker-compose.yml` so end user doesn't have to deal with PostgreSQL directly.
Docker is probably going to be the ideal way to host this.

## For Now 
### Linux 
 1. Install PostgreSQL ideally on the same server you want to host AlterForm on.
 2. Configure the `pg_hba.conf` and `postgresql.conf` files to allow connections from your server
 3. Create a dedicated postgresql user for alterform with psql.
 4. Create a database in postgresql named whatever you want. (remember these for your connection string)
 5. Assign ownership of that database to the user you created in step 3.
 6. Install latest dotnet 11 sdk + dotnet ef (`dotnet tool install --global dotnet-ef`)
 7. Inside the repo root run the following commands
  - `dotnet restore`
  - `dotnet package update`
  - `dotnet user-secrets set "ConnectionStrings:ConnectionStringName" "Host=localhost;Port=5432;UserID=PGUSER;Password=PGPASSWORD;Database=alterform"`
  - `dotnet user-secrets set "AlterAdmin:Email" "(Your Email)"`
  - `dotnet user-secrets set "AlterAdmin:Password" "(Your Password)"`
  - `dotnet ef database update` 
  - `dotnet publish -c Release -r linux-x64 --self-contained`
 8. Copy the contents of `~/bin/Release/net11.0/linux-x64/publish` to wherever your prod folder is
 9. (recommended) create a dedicated service account with scoped permissions to run AlterForm as a systemd service or docker container.


### Linux Tips
 - Use a reverse proxy like nginx and keep the port bound to something like 7000
 - Don't forget to `chmod +x` , configure selinux and all that fun stuff

 