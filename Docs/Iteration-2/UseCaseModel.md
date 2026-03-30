# Iteration 2
- Use Case: Query Providers by Address and Distance  
- Actors: User, Nominatim Geocoding Container  
- Goals: Provide user with a list of dental providers within a certain radius of a given address.  
- Preconditions:  
  - Program is installed on system  
  - Nominatim geocoding service container is running
- Description: User submits a physical address and distance radius. The system returns providers in that area.

- Steps:

| Actor Action | System Response |
| ------------- | --------------- |
| 1. User navigates to URL of web application|  |
|  | 2. Web server presents user with web application |
| 3. User enters an address and distance radius, then submits search request |  |
|  | 4. System sends address to Nominatim geocoding container |
| 5. Nominatim container returns latitude and longitude for the address |  |
|  | 6. System uses returned longitude and latitude to query provider database within radius |
|  | 7. Web application displays list of providers within the specified distance |

- Postconditions: Web app continues to display providers until user repeates step 3 with new address or radius.