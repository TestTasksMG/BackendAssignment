# BackendAssignment
test task completed for AI-loving employer who asked to remain anonymous

below are instructions provided by employer who asked to complete this test task:

Context:
Imagine you have API providing some big resource that takes long time to load/create like full book,
so you want to save as much resources as possible, so you are going to cache the resource and implement
throttling to prevent overloading the system.
 
Main Requirements:
Write a class implementing IApiService interface, with the following specification:
1. calls to IApiService methods, should be throttled according to the provided ThrottleSettings
2. IApiServices methods should use IResourceProviders methods to get/update underlying resource,
   those methods can be long-running so use caching (without expiration) by ResourceId where
   10 parallel IApiService.GetResource calls on same ResourceId should trigger only 1 IResourceProvider.GetResource call
3. use Read/Write pattern for parallel access on IApiService methods where updating resource will block reading
   on same ResourceId, but reading should not block updating or parallel reading on same ResourceId
   (requests to different ResourceIds do not block each other)   
  
- implement ApiServiceFactory - used only in tests
- IApiService implementation should have singleton lifetime
- if you feel something is not clear or ambiguous, use your best judgment of what seems to be most suitable based 
  on project specification and provide a short explanation in the comments about what direction you took and why
    (example: 
    // I will assume that parameter "name" in method AddCustomerName(string name) is a valid UTF name and not 
    // validate explicitly things like length, special characters, slurs etc. (even though in the production app we would consider it)

Implementation Guidelines:
- the task is designed to take around 2-4 hours for senior developers to complete, focus on quality over the "happy path" solution,
  we want to be respectful of your time, so in case you would cross 4 hour mark, just document your intentions in a way
  other developer would be able to follow/understand
- you can modify any code in the project as you see fit as long as it does not change the above specification, so even adding
  constructors, or changing property visibility in provided code is fine. Same for tests, just make sure that they still pass
- (optional) we also included out .DotSettings file config for code format, so you can use close to the same formatting as we do
- use comments to convey potential application pain points/issues that are outside of scope of this task (or your available time),
  but you would consider in a production application, but at the same time avoid unnecessary comments that just describe what the code does
- half-implementing a feature and not including comments to cover full problem scope, shows lack of clear understanding 
  of underlying programming issue and is considered the worst possible error you can make in this assignment
- comments are not a replacement for clean code
- the simple included tests are meant only as a good-faith help, passing them is in no sense indication of the final evaluation result
  or the whole application fulfilling the main 3 requirements, you application will be tested using more complex scenarios,
  feel free to add your own ones

Evaluation Criteria:
- functionality in ALL scenarios
- readability
- clean code and code design
- app/system design including comments
