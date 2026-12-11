using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TheatreAds.Api.Entities;

namespace TheatreAds.Api.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db, string? appDataDir = null)
    {
        if (!db.Database.IsNpgsql())
            await EnsureLocalDbDatabaseCreatedAsync(db, appDataDir);
        await db.Database.MigrateAsync();

        if (!await db.AdminUsers.AnyAsync())
        {
            db.AdminUsers.Add(new AdminUser
            {
                Username = "admin",
                FullName = "System Administrator",
                Email = "admin@cinereachmedia.in",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = "SuperAdmin",
                IsActive = true
            });
        }

        if (!await db.StaffUsers.AnyAsync())
        {
            db.StaffUsers.AddRange(
                new StaffUser
                {
                    FullName = "Priya Sharma",
                    Email = "priya.sharma@cinereachmedia.in",
                    MobileNumber = "9820011223",
                    Designation = "Senior Media Executive",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff@123"),
                    Role = "Staff",
                    IsActive = true
                },
                new StaffUser
                {
                    FullName = "Rohan Deshmukh",
                    Email = "rohan.deshmukh@cinereachmedia.in",
                    MobileNumber = "9820044556",
                    Designation = "Regional Account Manager",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff@123"),
                    Role = "Staff",
                    IsActive = true
                }
            );
        }

        var requiredFormats = new List<AdvertisingFormat>
        {
            new()
            {
                Name = "Advertising in Theatres Screen",
                Description = "High-impact commercials, slides, and video spots projected on main cinema screens across multiplexes and single screens.",
                IconName = "bi-film",
                SampleImageUrl = "/images/services/screen-ad.svg",
                DisplayOrder = 1,
                IsActive = true
            },
            new()
            {
                Name = "Stairs",
                Description = "High-visibility theatre staircase riser and step branding along audience entry and exit pathways.",
                IconName = "bi-bar-chart-steps",
                SampleImageUrl = "/images/services/stairs-ad.svg",
                DisplayOrder = 2,
                IsActive = true
            },
            new()
            {
                Name = "Walls",
                Description = "Large-format lobby, corridor, and auditorium wall wraps & backlit panels capturing attention at every show.",
                IconName = "bi-bricks",
                SampleImageUrl = "/images/services/walls-ad.svg",
                DisplayOrder = 3,
                IsActive = true
            },
            new()
            {
                Name = "Tubs",
                Description = "Co-branded popcorn tubs and beverage cups placed directly in moviegoers' hands inside the auditorium.",
                IconName = "bi-cup-straw",
                SampleImageUrl = "/images/services/tubs-ad.svg",
                DisplayOrder = 4,
                IsActive = true
            },
            new()
            {
                Name = "Video Shoot",
                Description = "End-to-end commercial ad film scripting, shooting, voiceover, and 2K/4K cinema mastering.",
                IconName = "bi-camera-video",
                SampleImageUrl = "/images/services/video-shoot.svg",
                DisplayOrder = 5,
                IsActive = true
            },
            new()
            {
                Name = "Censor Certificate",
                Description = "Complete CBFC censor board certification filing, documentation, and approval support for cinema ads.",
                IconName = "bi-patch-check",
                SampleImageUrl = "/images/services/censor-cert.svg",
                DisplayOrder = 6,
                IsActive = true
            },
            new()
            {
                Name = "Designing",
                Description = "Creative motion slides, static cinema creatives, lobby standees, wall artwork, and tub packaging design.",
                IconName = "bi-palette",
                SampleImageUrl = "/images/services/designing.svg",
                DisplayOrder = 7,
                IsActive = true
            },
            new()
            {
                Name = "On-Screen Cinema Advertising",
                Description = "Pre-show and interval commercials projected on the main cinema screen with full surround sound.",
                IconName = "bi-film",
                SampleImageUrl = "/images/services/screen-ad.svg",
                DisplayOrder = 8,
                IsActive = true
            },
            new()
            {
                Name = "Slide Advertising",
                Description = "Static and animated high-resolution digital slides displayed before trailers and during movie intervals.",
                IconName = "bi-easel2",
                SampleImageUrl = "/images/services/designing.svg",
                DisplayOrder = 9,
                IsActive = true
            },
            new()
            {
                Name = "Video Advertising",
                Description = "10 to 60-second HD/4K commercial spots synced across multiplex and single-screen auditoriums.",
                IconName = "bi-camera-reels",
                SampleImageUrl = "/images/services/video-shoot.svg",
                DisplayOrder = 10,
                IsActive = true
            },
            new()
            {
                Name = "Lobby Advertising",
                Description = "Standees, digital LED kiosks, box-office branding, and experiential activations in theatre foyers.",
                IconName = "bi-display",
                SampleImageUrl = "/images/services/walls-ad.svg",
                DisplayOrder = 11,
                IsActive = true
            },
            new()
            {
                Name = "Other",
                Description = "Custom cinema branding packages including seat-back branding, ticket jacket ads, and premiere sponsorships.",
                IconName = "bi-stars",
                SampleImageUrl = "/images/services/screen-ad.svg",
                DisplayOrder = 12,
                IsActive = true
            }
        };

        foreach (var reqFmt in requiredFormats)
        {
            var existing = await db.AdvertisingFormats.FirstOrDefaultAsync(f => f.Name == reqFmt.Name);
            if (existing == null)
            {
                db.AdvertisingFormats.Add(reqFmt);
            }
            else
            {
                existing.DisplayOrder = reqFmt.DisplayOrder;
                existing.IconName = reqFmt.IconName;
                existing.Description = reqFmt.Description;
                if (string.IsNullOrWhiteSpace(existing.SampleImageUrl))
                    existing.SampleImageUrl = reqFmt.SampleImageUrl;
            }
        }

        if (!await db.EmailSettings.AnyAsync())
        {
            db.EmailSettings.Add(new EmailSetting
            {
                SmtpHost = "smtp.example.com",
                SmtpPort = 587,
                EnableSsl = true,
                SenderName = "CineReach Theatre Advertising",
                SenderEmail = "noreply@cinereachmedia.in",
                Username = "",
                EncryptedPassword = "",
                AdminNotificationEmail = "enquiries@cinereachmedia.in",
                SendCustomerAcknowledgement = true
            });
        }

        if (!await db.SiteSettings.AnyAsync())
        {
            db.SiteSettings.Add(new SiteSetting
            {
                CompanyName = "CineReach Media Pvt. Ltd.",
                OfficeTitle = "Head Office",
                AddressLine = "402, Pinnacle Business Park, Andheri West, Mumbai, Maharashtra 400053",
                ShortAddress = "Andheri West, Mumbai 400053, India",
                Phone = "+91 22 4090 8800",
                AlternatePhone = "1800 102 4499",
                ContactEmail = "enquiries@cinereachmedia.in",
                ContactPointName = "Sales & Agency Desk",
                BusinessHours = "Mon – Sat, 9:30 AM – 7:00 PM IST"
            });
        }

        await db.SaveChangesAsync();

        // Seed initial States, Cities, and sample Theatres ONLY when States table is empty (initial testing setup)
        if (!await db.States.AnyAsync())
        {
            var mh = new State { Name = "Maharashtra", Code = "MH", IsActive = true };
            var dl = new State { Name = "Delhi", Code = "DL", IsActive = true };
            var ka = new State { Name = "Karnataka", Code = "KA", IsActive = true };
            var tg = new State { Name = "Telangana", Code = "TG", IsActive = true };
            var tn = new State { Name = "Tamil Nadu", Code = "TN", IsActive = true };
            var gj = new State { Name = "Gujarat", Code = "GJ", IsActive = true };
            db.States.AddRange(mh, dl, ka, tg, tn, gj);
            await db.SaveChangesAsync();

            var mumbai = new City { StateId = mh.Id, Name = "Mumbai", IsActive = true };
            var pune = new City { StateId = mh.Id, Name = "Pune", IsActive = true };
            var nagpur = new City { StateId = mh.Id, Name = "Nagpur", IsActive = true };
            var newDelhi = new City { StateId = dl.Id, Name = "New Delhi", IsActive = true };
            var bengaluru = new City { StateId = ka.Id, Name = "Bengaluru", IsActive = true };
            var mysuru = new City { StateId = ka.Id, Name = "Mysuru", IsActive = true };
            var hyderabad = new City { StateId = tg.Id, Name = "Hyderabad", IsActive = true };
            var chennai = new City { StateId = tn.Id, Name = "Chennai", IsActive = true };
            var ahmedabad = new City { StateId = gj.Id, Name = "Ahmedabad", IsActive = true };
            db.Cities.AddRange(mumbai, pune, nagpur, newDelhi, bengaluru, mysuru, hyderabad, chennai, ahmedabad);
            await db.SaveChangesAsync();

            var formats = await db.AdvertisingFormats.OrderBy(f => f.DisplayOrder).ToListAsync();
            var onScreen = formats.First(f => f.Name.StartsWith("On-Screen"));
            var slide = formats.First(f => f.Name.StartsWith("Slide"));
            var video = formats.First(f => f.Name.StartsWith("Video"));
            var lobby = formats.First(f => f.Name.StartsWith("Lobby"));

            var sampleTheatres = new List<(Theatre theatre, int[] formatIds, string[] screenTypes)>
            {
                (new Theatre {
                    TheatreCode = "TH-0001", Name = "PVR ICON: Phoenix Palladium", CinemaChain = "PVR INOX",
                    StateId = mh.Id, CityId = mumbai.Id, Address = "462, Senapati Bapat Marg, Lower Parel", PinCode = "400013",
                    NumberOfScreens = 9, ContactPerson = "Vikram Mehta", ContactNumber = "9820123456", Email = "lowerparel@pvr-sample.in", IsActive = true
                }, new[] { onScreen.Id, slide.Id, video.Id, lobby.Id }, new[] { "IMAX", "4DX", "Dolby Atmos", "2D" }),

                (new Theatre {
                    TheatreCode = "TH-0002", Name = "INOX Megaplex: Inorbit Mall", CinemaChain = "PVR INOX",
                    StateId = mh.Id, CityId = mumbai.Id, Address = "New Link Road, Malad West", PinCode = "400064",
                    NumberOfScreens = 11, ContactPerson = "Sneha Kulkarni", ContactNumber = "9820987654", Email = "malad@inox-sample.in", IsActive = true
                }, new[] { onScreen.Id, video.Id, lobby.Id }, new[] { "IMAX", "2D", "3D" }),

                (new Theatre {
                    TheatreCode = "TH-0003", Name = "Cinépolis: Seasons Mall", CinemaChain = "Cinépolis",
                    StateId = mh.Id, CityId = pune.Id, Address = "Magarpatta City, Hadapsar", PinCode = "411013",
                    NumberOfScreens = 15, ContactPerson = "Amit Joshi", ContactNumber = "9823011122", Email = "seasons@cinepolis-sample.in", IsActive = true
                }, new[] { onScreen.Id, slide.Id, video.Id, lobby.Id }, new[] { "IMAX", "4DX", "2D" }),

                (new Theatre {
                    TheatreCode = "TH-0004", Name = "PVR Director's Cut: Ambience Mall", CinemaChain = "PVR INOX",
                    StateId = dl.Id, CityId = newDelhi.Id, Address = "Nelson Mandela Marg, Vasant Kunj", PinCode = "110070",
                    NumberOfScreens = 7, ContactPerson = "Karan Malhotra", ContactNumber = "9811022334", Email = "vasantkunj@pvr-sample.in", IsActive = true
                }, new[] { onScreen.Id, video.Id, lobby.Id }, new[] { "Luxe", "Dolby Atmos", "2D" }),

                (new Theatre {
                    TheatreCode = "TH-0005", Name = "PVR Forum Rex Walk", CinemaChain = "PVR INOX",
                    StateId = ka.Id, CityId = bengaluru.Id, Address = "Brigade Road, Shanthala Nagar, Ashok Nagar", PinCode = "560001",
                    NumberOfScreens = 8, ContactPerson = "Deepak Rao", ContactNumber = "9845033445", Email = "brigade@pvr-sample.in", IsActive = true
                }, new[] { onScreen.Id, slide.Id, video.Id }, new[] { "IMAX", "Dolby Atmos", "2D" }),

                (new Theatre {
                    TheatreCode = "TH-0006", Name = "AMB Cinemas: Gachibowli", CinemaChain = "Asian Multiplexes",
                    StateId = tg.Id, CityId = hyderabad.Id, Address = "Sarath City Capital Mall, Kondapur", PinCode = "500084",
                    NumberOfScreens = 7, ContactPerson = "Suresh Reddy", ContactNumber = "9849055667", Email = "amb@ambcinemas-sample.in", IsActive = true
                }, new[] { onScreen.Id, slide.Id, video.Id, lobby.Id }, new[] { "Laser 4K", "Dolby Atmos", "3D" }),

                (new Theatre {
                    TheatreCode = "TH-0007", Name = "Sathyam Cinemas (SPI)", CinemaChain = "PVR INOX",
                    StateId = tn.Id, CityId = chennai.Id, Address = "8, Thiru-Vi-Ka Road, Royapettah", PinCode = "600014",
                    NumberOfScreens = 6, ContactPerson = "Arvind Krishnan", ContactNumber = "9840077889", Email = "sathyam@spi-sample.in", IsActive = true
                }, new[] { onScreen.Id, slide.Id, lobby.Id }, new[] { "Dolby Atmos", "2D", "3D" }),

                (new Theatre {
                    TheatreCode = "TH-0008", Name = "Miraj Cinemas: Shalin Square", CinemaChain = "Miraj Cinemas",
                    StateId = gj.Id, CityId = ahmedabad.Id, Address = "SG Highway, Bodakdev", PinCode = "380054",
                    NumberOfScreens = 5, ContactPerson = "Nikhil Patel", ContactNumber = "9825099001", Email = "ahmedabad@miraj-sample.in", IsActive = true
                }, new[] { onScreen.Id, slide.Id, video.Id }, new[] { "2D", "3D" })
            };

            foreach (var (t, fIds, screenTypes) in sampleTheatres)
            {
                db.Theatres.Add(t);
                await db.SaveChangesAsync();

                foreach (var fid in fIds)
                {
                    db.TheatreAdvertisingFormats.Add(new TheatreAdvertisingFormat
                    {
                        TheatreId = t.Id,
                        AdvertisingFormatId = fid
                    });
                }

                for (int i = 1; i <= Math.Min(t.NumberOfScreens, 4); i++)
                {
                    db.TheatreScreens.Add(new TheatreScreen
                    {
                        TheatreId = t.Id,
                        ScreenName = $"Audi {i}",
                        SeatingCapacity = 180 + (i * 35),
                        ScreenType = screenTypes[(i - 1) % screenTypes.Length],
                        IsActive = true
                    });
                }
                await db.SaveChangesAsync();
            }
        }

        // Ensure sample theatres (TH-0001..TH-0008) also include the core theatre service formats
        var coreServiceNames = new[]
        {
            "Advertising in Theatres Screen", "Stairs", "Walls", "Tubs",
            "Video Shoot", "Censor Certificate", "Designing"
        };
        var coreServiceIds = await db.AdvertisingFormats
            .Where(f => coreServiceNames.Contains(f.Name))
            .Select(f => f.Id)
            .ToListAsync();

        var sampleIds = await db.Theatres
            .Where(t => t.TheatreCode.StartsWith("TH-000"))
            .Select(t => t.Id)
            .ToListAsync();

        foreach (var tid in sampleIds)
        {
            foreach (var fid in coreServiceIds)
            {
                bool mapped = await db.TheatreAdvertisingFormats
                    .AnyAsync(tf => tf.TheatreId == tid && tf.AdvertisingFormatId == fid);
                if (!mapped)
                {
                    db.TheatreAdvertisingFormats.Add(new TheatreAdvertisingFormat
                    {
                        TheatreId = tid,
                        AdvertisingFormatId = fid
                    });
                }
            }
        }
        await db.SaveChangesAsync();

        // Clean up legacy placeholder zero PIN codes ("000000", "00000")
        await db.Theatres
            .Where(t => t.PinCode == "000000" || t.PinCode == "00000" || t.PinCode == "0")
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.PinCode, ""));

        // Normalize legacy enquiry statuses to current labels
        await db.Enquiries
            .Where(e => e.Status == "Quotation Sent")
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Status, "Proposal Sent"));
        await db.Enquiries
            .Where(e => e.Status == "Negotiation")
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Status, "Negotiation in Process"));
        await db.Enquiries
            .Where(e => e.Status == "Rejected")
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Status, "Not interested"));

        // Ensure any existing customer accounts have default mobile-number password hash
        var customersWithoutPwd = await db.Customers
            .Where(c => c.PasswordHash == null || c.PasswordHash == "")
            .ToListAsync();
        foreach (var c in customersWithoutPwd)
        {
            c.PasswordHash = BCrypt.Net.BCrypt.HashPassword(c.MobileNumber);
        }
        if (customersWithoutPwd.Count > 0)
            await db.SaveChangesAsync();

        if (!await db.MoviePosters.AnyAsync())
        {
            db.MoviePosters.AddRange(
                new MoviePoster
                {
                    Title = "MAHA SAMRAT",
                    ReleaseDate = new DateTime(2026, 12, 25),
                    Language = "Hindi / Marathi / Telugu",
                    Genre = "Action Epic",
                    Description = "Mega festive holiday release across 1,200+ screens nationwide. Prime pre-show & interval ad slots open.",
                    PosterUrl = "/images/posters/poster-blockbuster-1.svg",
                    IsActive = true,
                    DisplayOrder = 1
                },
                new MoviePoster
                {
                    Title = "DIL KI RAAH",
                    ReleaseDate = new DateTime(2027, 1, 15),
                    Language = "Hindi",
                    Genre = "Family Entertainer",
                    Description = "High family-audience footfall expected across Metro & Tier-2 multiplexes.",
                    PosterUrl = "/images/posters/poster-family-2.svg",
                    IsActive = true,
                    DisplayOrder = 2
                },
                new MoviePoster
                {
                    Title = "MISSION SURYA",
                    ReleaseDate = new DateTime(2027, 1, 26),
                    Language = "Hindi / Tamil / English",
                    Genre = "Sci-Fi Thriller",
                    Description = "Republic Day weekend tentpole release — ideal for youth, auto, BFSI & tech brands.",
                    PosterUrl = "/images/posters/poster-thriller-3.svg",
                    IsActive = true,
                    DisplayOrder = 3
                }
            );
            await db.SaveChangesAsync();
        }
    }

    private static async Task EnsureLocalDbDatabaseCreatedAsync(AppDbContext db, string? appDataDir)
    {
        var connStr = db.Database.GetConnectionString();
        if (string.IsNullOrWhiteSpace(connStr) || string.IsNullOrWhiteSpace(appDataDir))
            return;

        var builder = new SqlConnectionStringBuilder(connStr);
        if (!builder.DataSource.Contains("localdb", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(builder.InitialCatalog))
            return;

        var dbName = builder.InitialCatalog;
        var mdfPath = Path.Combine(appDataDir, $"{dbName}.mdf");
        var ldfPath = Path.Combine(appDataDir, $"{dbName}_log.ldf");
        Directory.CreateDirectory(appDataDir);

        builder.InitialCatalog = "master";
        builder.AttachDBFilename = string.Empty;

        await using var conn = new SqlConnection(builder.ConnectionString);
        await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            IF DB_ID(@dbName) IS NULL
            BEGIN
                DECLARE @sql NVARCHAR(MAX) =
                    N'CREATE DATABASE [' + REPLACE(@dbName, N']', N']]') + N'] ON PRIMARY (NAME = N''' + @dbName + N''', FILENAME = N''' + @mdf + N''') LOG ON (NAME = N''' + @dbName + N'_log'', FILENAME = N''' + @ldf + N''')';
                EXEC sp_executesql @sql;
            END";
        cmd.Parameters.AddWithValue("@dbName", dbName);
        cmd.Parameters.AddWithValue("@mdf", mdfPath);
        cmd.Parameters.AddWithValue("@ldf", ldfPath);
        await cmd.ExecuteNonQueryAsync();
    }
}
