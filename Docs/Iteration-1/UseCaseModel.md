# Iteration 0.5
- Use Case: Query Providers
- Actors: User, Admin
- Goals: Provide user with a list of all available dental providers.
- Preconditions: Program is installed on system.
- Description: Admin starts web server.  User accesses web application and requests list of dental providers.
- Steps:

| Actor Action| System Response |
| -------------- | --------------- |
| 1. Admin runs program to host web server |  |
|  | 2. System hosts web application on local port |
| 3. User navigates to URL of web applcation |  |
|  | 4. Web server presents user with web application  |
| 5. User uses web application to request available providers in a particular state|  |
|  | 6. Web server displays list of available providers |

- Postconditions: Web app continues to display providers until web server is restarted
