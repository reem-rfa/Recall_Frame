-- =====================================================================
-- RecallFrame - one-click database setup (creates RecallFrameDb).
-- Runs: 001 -> 002 -> 003 -> 004 -> 006. Safe to run more than once.
-- (005_SeedDemoData.sql is NOT included: it is optional demo data.)
--
-- OPTION A - Command line (recommended, no editing needed):
--   Open a terminal INSIDE this "Database" folder, then run:
--     sqlcmd -S localhost\SQLEXPRESS -E -C -I -i 000_RunAll.sql
--   (Replace localhost\SQLEXPRESS with your server, e.g. (localdb)\MSSQLLocalDB)
--
-- OPTION B - SSMS with this file:
--   1) Query > SQLCMD Mode (must be enabled).
--   2) Change ScriptsDir below to the full path of this "Database" folder,
--      e.g.  :setvar ScriptsDir "D:\RecallFrame\Database"
--   3) Execute (F5).
--
-- OPTION C - SSMS without SQLCMD Mode (simplest):
--   Open and Execute each file in this order:
--     001_CreateDatabase.sql
--     002_CreateTables.sql
--     003_CreateRelations.sql
--     004_CreateIndexes.sql
--     006_ContactMessages.sql
--     005_SeedDemoData.sql   (optional demo data)
-- =====================================================================
:on error exit
:setvar ScriptsDir "."

:r $(ScriptsDir)\001_CreateDatabase.sql
:r $(ScriptsDir)\002_CreateTables.sql
:r $(ScriptsDir)\003_CreateRelations.sql
:r $(ScriptsDir)\004_CreateIndexes.sql
:r $(ScriptsDir)\006_ContactMessages.sql

PRINT N'RecallFrameDb is ready.';
GO
