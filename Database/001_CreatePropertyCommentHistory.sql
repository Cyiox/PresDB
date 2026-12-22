/* This files purpose is to create a table, PropertyCommentHistory, so that comment organization is seemless. It creates fields to track who edited a comment, and when it was edited so that future revisions understand more context. 

This file in particular is focused on developer tools / testing, as this should only have to be done once in production. It is not expected that this file will be run multiple times, but it is written so that if it is run multiple times, it will not cause any issues.
*/
IF OBJECT_ID(N'dbo.PropertyCommentHistory', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.PropertyCommentHistory (
            PropertyCommentHistoryID INT            IDENTITY (1, 1) NOT NULL CONSTRAINT PK_PropertyCommentHistory PRIMARY KEY,
            PropertyID               INT            NOT NULL,
            CommentText              NVARCHAR (MAX) NOT NULL,
            EditedAt                 DATETIME2 (7)  CONSTRAINT DF_PropertyCommentHistory_EditedAt DEFAULT SYSUTCDATETIME() NOT NULL,
            EditedBy                 NVARCHAR (255) NOT NULL
        );
    END

IF NOT EXISTS (SELECT 1
               FROM   sys.indexes
               WHERE  object_id = OBJECT_ID(N'dbo.PropertyCommentHistory')
                      AND name = N'IX_PropertyCommentHistory_PropertyID_EditedAt')
    BEGIN
        CREATE INDEX IX_PropertyCommentHistory_PropertyID_EditedAt
            ON dbo.PropertyCommentHistory(PropertyID, EditedAt DESC);
    END

IF NOT EXISTS (SELECT 1
               FROM   sys.indexes
               WHERE  object_id = OBJECT_ID(N'dbo.Properties')
                      AND has_filter = 0
                      AND is_unique = 1)
   AND NOT EXISTS (SELECT   PropertyID
                   FROM     dbo.Properties
                   GROUP BY PropertyID
                   HAVING   COUNT(*) > 1)
    BEGIN
        CREATE UNIQUE INDEX UX_Properties_PropertyID
            ON dbo.Properties(PropertyID);
    END

IF NOT EXISTS (SELECT 1
               FROM   sys.foreign_keys
               WHERE  name = N'FK_PropertyCommentHistory_Properties'
                      AND parent_object_id = OBJECT_ID(N'dbo.PropertyCommentHistory'))
    BEGIN
        ALTER TABLE dbo.PropertyCommentHistory
            ADD CONSTRAINT FK_PropertyCommentHistory_Properties FOREIGN KEY (PropertyID) REFERENCES dbo.Properties (PropertyID);
    END