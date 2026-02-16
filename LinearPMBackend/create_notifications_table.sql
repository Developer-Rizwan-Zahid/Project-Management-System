-- Create Notifications table
CREATE TABLE IF NOT EXISTS "Notifications" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" INTEGER NOT NULL,
    "Message" VARCHAR(280) NOT NULL,
    "IsRead" BOOLEAN NOT NULL DEFAULT FALSE,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    CONSTRAINT "FK_Notifications_Users_UserId" 
        FOREIGN KEY ("UserId") 
        REFERENCES "Users"("Id") 
        ON DELETE CASCADE
);

-- Create index for better query performance
CREATE INDEX IF NOT EXISTS "IX_Notifications_UserId" ON "Notifications"("UserId");

-- Create index for unread notifications queries
CREATE INDEX IF NOT EXISTS "IX_Notifications_UserId_IsRead" ON "Notifications"("UserId", "IsRead");



