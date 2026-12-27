# OUTSIDE project specification

The MVC foundation and SQL Server schema are complete. The features below remain planned.

## Scope

Explorers will publish Adventure Stories about personal experiences and Adventure Routes with ordered stops. Places and itinerary management will let authors select locations and arrange visits. Explore and search will help readers discover adventures by category or place.

Members will like adventures, post comments and save favorites. Adventure Remix will let members personalize an existing adventure while retaining its source. User profiles will showcase contributions. Authentication will establish identity and authorization will restrict editing and administrative actions. The administration dashboard will support user and content management.

## Entities in DB_KarbalInass

| Entity | Purpose |
| --- | --- |
| ApplicationUser | Member identity and profile |
| Adventure | Published story or route and its author |
| Category | Adventure classification |
| Place | Reusable location |
| AdventureStop | Position of a place in an itinerary |
| Comment | Member response to an adventure |
| Like | Member appreciation of an adventure |
| Favorite | Member bookmark |
| AdventureRemix | Link between a personalized adventure and its source |

## Roadmap

1. Project initialization
2. Database design and entities
3. Authentication and authorization
4. Global layout and navigation
5. Adventure management
6. Places and itinerary management
7. Explore and search
8. Community interactions
9. Adventure Remix
10. User profiles
11. Administration dashboard
12. Testing and finalization

