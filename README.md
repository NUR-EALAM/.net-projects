# Tier_X_App

## First administrator setup

Public registration always creates a Customer. To create the first administrator, set the `BootstrapAdmin__Key` environment variable to a strong, temporary secret before starting the app, then enter that same value in the **First admin setup key** field while registering. The key only works while the database has no Admin account. Remove the environment variable after the first administrator is created. Do not commit the key to source control.

Administrator accounts can then provision customer records through the protected Customers API. Customer cart access requires a signed-in account whose email matches the customer record.
