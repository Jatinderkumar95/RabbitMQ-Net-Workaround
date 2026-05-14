1. an Event Bus 
    > is the "nervous system" of an application. 
    > It acts as a centralized communication channel that allows different parts of a system to talk to each other without needing to be directly connected.

    > The Event Bus is a Pattern: It is the conceptual design of how messages flow. It describes the "Publish/Subscribe" (Pub/Sub) mechanism.

2. The Message Broker
    > is the Software: It is the actual technology or "middleware" that implements the Event Bus. Examples include Apache Kafka, RabbitMQ, or AWS


3. Exchange: 
    > The "Mail Room." It receives messages from your application and decides where to send them based on routing rules.

4. Queue: 
    > The "Mailbox." This is where messages sit and wait until a consumer is ready to process them.
    > personality & its survival rules
        > Durable - queue definition Either saved/stored on disk or not. it decides that queue will be there after server crashes or restarts
        > Exclusive - if true then Only the specific connection that created the queue can use it. As soon as that connection closes (or the app crashes), the queue is deleted immediately 
        > autodelete - if true Then queue will delete itself, but only after at least one consumer has connected to it and then all consumers have disconnected.
        > passive - if true then You are telling RabbitMQ: "I’m not trying to create this. I just want to see if it already exists.". If it doesn't exist, the server throws a 404 error and closes your channel.
    

5. Binding: 
    > The "Link." This is the rule that connects an Exchange to a Queue.

Tips:
    > If you try to declare a queue that already exists but with different settings (e.g., trying to change a durable queue to non-durable), RabbitMQ will throw an error.
    > When passing Empty String ("") during queue declaration: RabbitMQ generates a unique, random name (e.g., amq.gen-J82...). This is great for temporary response queues where you don't care what the name is, as long as it's unique.