BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223202214_AddUniqueLanguageKeyName'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LanguageKeys]') AND [c].[name] = N'Name');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [LanguageKeys] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [LanguageKeys] ALTER COLUMN [Name] nvarchar(250) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223202214_AddUniqueLanguageKeyName'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LanguageKeys]') AND [c].[name] = N'Description');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [LanguageKeys] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [LanguageKeys] ALTER COLUMN [Description] nvarchar(1000) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223202214_AddUniqueLanguageKeyName'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LanguageKeys_Name] ON [LanguageKeys] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223202214_AddUniqueLanguageKeyName'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223202214_AddUniqueLanguageKeyName', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226091822_AddUniqueProductSku'
)
BEGIN
    DROP INDEX [IX_Products_Slug] ON [Products];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226091822_AddUniqueProductSku'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'SKU');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [Products] ALTER COLUMN [SKU] nvarchar(450) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226091822_AddUniqueProductSku'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Products_SKU] ON [Products] ([SKU]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226091822_AddUniqueProductSku'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226091822_AddUniqueProductSku', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226192342_AddCheckoutAttemptId'
)
BEGIN
    ALTER TABLE [Payments] ADD [CheckoutAttemptId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226192342_AddCheckoutAttemptId'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Payments_CheckoutAttemptId] ON [Payments] ([CheckoutAttemptId]) WHERE [CheckoutAttemptId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261226192342_AddCheckoutAttemptId'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261226192342_AddCheckoutAttemptId', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227195652_AddInventoryReservations'
)
BEGIN
    CREATE TABLE [InventoryReservations] (
        [Id] bigint NOT NULL IDENTITY,
        [OrderId] bigint NOT NULL,
        [ProductId] bigint NOT NULL,
        [Quantity] int NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [ExpiresAtUtc] datetime2 NOT NULL,
        [ReleasedAtUtc] datetime2 NULL,
        [ConsumedAtUtc] datetime2 NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_InventoryReservations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InventoryReservations_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InventoryReservations_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227195652_AddInventoryReservations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InventoryReservations_OrderId_ProductId] ON [InventoryReservations] ([OrderId], [ProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227195652_AddInventoryReservations'
)
BEGIN
    CREATE INDEX [IX_InventoryReservations_ProductId] ON [InventoryReservations] ([ProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227195652_AddInventoryReservations'
)
BEGIN
    CREATE INDEX [IX_InventoryReservations_Status_ExpiresAtUtc] ON [InventoryReservations] ([Status], [ExpiresAtUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227195652_AddInventoryReservations'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261227195652_AddInventoryReservations', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229193349_AddRazorpayWebhookEvents'
)
BEGIN
    CREATE TABLE [RazorpayWebhookEvents] (
        [Id] bigint NOT NULL IDENTITY,
        [EventId] nvarchar(150) NOT NULL,
        [EventType] nvarchar(100) NOT NULL,
        [Status] nvarchar(30) NOT NULL,
        [ProcessedAtUtc] datetime2 NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_RazorpayWebhookEvents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229193349_AddRazorpayWebhookEvents'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RazorpayWebhookEvents_EventId] ON [RazorpayWebhookEvents] ([EventId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229193349_AddRazorpayWebhookEvents'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261229193349_AddRazorpayWebhookEvents', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194158_AddWebhookProcessingLease'
)
BEGIN
    ALTER TABLE [RazorpayWebhookEvents] ADD [AttemptCount] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194158_AddWebhookProcessingLease'
)
BEGIN
    ALTER TABLE [RazorpayWebhookEvents] ADD [GatewayPaymentId] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194158_AddWebhookProcessingLease'
)
BEGIN
    ALTER TABLE [RazorpayWebhookEvents] ADD [LastErrorKey] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194158_AddWebhookProcessingLease'
)
BEGIN
    ALTER TABLE [RazorpayWebhookEvents] ADD [NextAttemptAtUtc] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194158_AddWebhookProcessingLease'
)
BEGIN
    ALTER TABLE [RazorpayWebhookEvents] ADD [ProcessingStartedAtUtc] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194158_AddWebhookProcessingLease'
)
BEGIN
    CREATE INDEX [IX_RazorpayWebhookEvents_Status_NextAttemptAtUtc] ON [RazorpayWebhookEvents] ([Status], [NextAttemptAtUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194158_AddWebhookProcessingLease'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261229194158_AddWebhookProcessingLease', N'10.0.13');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194903_AddWebhookProcessingLease1'
)
BEGIN
    ALTER TABLE [RazorpayWebhookEvents] ADD [ProcessingLeaseId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261229194903_AddWebhookProcessingLease1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261229194903_AddWebhookProcessingLease1', N'10.0.13');
END;

COMMIT;
GO

