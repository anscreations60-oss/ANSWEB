-- ============================================================================
-- Initial Seed Script (Advertising Formats & Services)
-- Note: AdminUsers and StaffUsers password hashes are seeded securely by
-- DbInitializer on first API startup (default admin: admin / Admin@123).
-- ============================================================================
USE [TheatreAdsDb];
GO

MERGE dbo.AdvertisingFormats AS target
USING (VALUES
    (N'Advertising in Theatres Screen', N'High-impact commercials, slides, and video spots projected on main cinema screens across multiplexes and single screens.', N'bi-film', 1, 1),
    (N'Stairs', N'High-visibility theatre staircase riser and step branding along audience entry and exit pathways.', N'bi-bar-chart-steps', 2, 1),
    (N'Walls', N'Large-format lobby, corridor, and auditorium wall wraps & backlit panels capturing attention at every show.', N'bi-bricks', 3, 1),
    (N'Tubs', N'Co-branded popcorn tubs and beverage cups placed directly in moviegoers'' hands inside the auditorium.', N'bi-cup-straw', 4, 1),
    (N'Video Shoot', N'End-to-end commercial ad film scripting, shooting, voiceover, and 2K/4K cinema mastering.', N'bi-camera-video', 5, 1),
    (N'Censor Certificate', N'Complete CBFC censor board certification filing, documentation, and approval support for cinema ads.', N'bi-patch-check', 6, 1),
    (N'Designing', N'Creative motion slides, static cinema creatives, lobby standees, wall artwork, and tub packaging design.', N'bi-palette', 7, 1),
    (N'On-Screen Cinema Advertising', N'Pre-show and interval commercials projected on the main cinema screen with full surround sound.', N'bi-film', 8, 1),
    (N'Slide Advertising', N'Static and animated high-resolution digital slides displayed before trailers and during movie intervals.', N'bi-easel2', 9, 1),
    (N'Video Advertising', N'10 to 60-second HD/4K commercial spots synced across multiplex and single-screen auditoriums.', N'bi-camera-reels', 10, 1),
    (N'Lobby Advertising', N'Standees, digital LED kiosks, box-office branding, and experiential activations in theatre foyers.', N'bi-display', 11, 1),
    (N'Other', N'Custom cinema branding packages including seat-back branding, ticket jacket ads, and premiere sponsorships.', N'bi-stars', 12, 1)
) AS src (Name, Description, IconName, DisplayOrder, IsActive)
ON target.Name = src.Name
WHEN NOT MATCHED THEN
    INSERT (Name, Description, IconName, DisplayOrder, IsActive)
    VALUES (src.Name, src.Description, src.IconName, src.DisplayOrder, src.IsActive);
GO
