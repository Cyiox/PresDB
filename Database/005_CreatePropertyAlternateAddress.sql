SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PropertyAlternateAddress](
	[PropertyAlternateAddressID] [int] IDENTITY(1,1) NOT NULL,
	[PropertyID] [int] NOT NULL,
	[Street] [nvarchar](100) NOT NULL,
	[Street2] [nvarchar](45) NULL,
	[City] [nvarchar](50) NOT NULL,
	[State] [nvarchar](2) NOT NULL,
	[Zip] [nvarchar](5) NOT NULL,
	[Zip4] [nvarchar](4) NULL,
	[RecAddDate] [datetime] NULL,
	[RecAddBy] [nvarchar](128) NULL,
	[RecModDate] [datetime] NULL,
	[RecModBy] [nvarchar](128) NULL,
 CONSTRAINT [PropertyAlternateAddress_PK] PRIMARY KEY CLUSTERED 
(
	[PropertyAlternateAddressID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [PropertyAlternateAddress_PropertyID] ON [dbo].[PropertyAlternateAddress]
(
	[PropertyID] ASC
)
INCLUDE([Street],[Street2],[City],[State],[Zip],[Zip4]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

ALTER TABLE [dbo].[PropertyAlternateAddress] ADD  CONSTRAINT [DF_PropertyAlternateAddress_RecAddDate]  DEFAULT (getdate()) FOR [RecAddDate]
GO

ALTER TABLE [dbo].[PropertyAlternateAddress]  WITH CHECK ADD  CONSTRAINT [PropertyAlternateAddress_FK_Properties] FOREIGN KEY([PropertyID])
REFERENCES [dbo].[Properties] ([PropertyID])
GO

ALTER TABLE [dbo].[PropertyAlternateAddress] CHECK CONSTRAINT [PropertyAlternateAddress_FK_Properties]
GO


