---- MODULE PlaceOrder ----
\* Model of OrderProcessingService.PlaceOrderAsync for one customer and two
\* overlapping calls (a double submit). Maps to:
\*   PlaceOrderAsync              (this module)
\*   GetProcessPaymentResultAsync (PaySucceeds / PayFails)
\*   SaveOrderDetailsAsync        (SaveOrder)
\*   _orderSettings.PlaceOrderWithLock and the named Mutex (Acquire / Release)
\*   NopOrderDefaults.OrderWithLockCacheKey (intervalHit)

EXTENDS FiniteSets, Integers, TLC

CONSTANTS Procs, PlaceOrderWithLock

ASSUME PlaceOrderWithLock \in BOOLEAN

VARIABLES pc, mutexOwner, intervalHit, charged, saved
vars == <<pc, mutexOwner, intervalHit, charged, saved>>

TypeOK ==
    /\ pc \in [Procs -> {"idle", "lock", "check", "pay", "save", "done"}]
    /\ mutexOwner \in SUBSET Procs
    /\ Cardinality(mutexOwner) <= 1
    /\ intervalHit \in BOOLEAN
    /\ charged \in [Procs -> BOOLEAN]
    /\ saved \in [Procs -> BOOLEAN]

Init ==
    /\ pc = [p \in Procs |-> "idle"]
    /\ mutexOwner = {}
    /\ intervalHit = FALSE
    /\ charged = [p \in Procs |-> FALSE]
    /\ saved = [p \in Procs |-> FALSE]

Start(p) ==
    /\ pc[p] = "idle"
    /\ pc' = [pc EXCEPT ![p] = IF PlaceOrderWithLock THEN "lock" ELSE "pay"]
    /\ UNCHANGED <<mutexOwner, intervalHit, charged, saved>>

Acquire(p) ==
    /\ PlaceOrderWithLock
    /\ pc[p] = "lock"
    /\ mutexOwner = {}
    /\ mutexOwner' = {p}
    /\ pc' = [pc EXCEPT ![p] = "check"]
    /\ UNCHANGED <<intervalHit, charged, saved>>

CheckCache(p) ==
    /\ PlaceOrderWithLock
    /\ pc[p] = "check"
    /\ mutexOwner = {p}
    /\ IF intervalHit
       THEN pc' = [pc EXCEPT ![p] = "done"]
       ELSE pc' = [pc EXCEPT ![p] = "pay"]
    /\ UNCHANGED <<mutexOwner, intervalHit, charged, saved>>

PaySucceeds(p) ==
    /\ pc[p] = "pay"
    /\ (~PlaceOrderWithLock \/ mutexOwner = {p})
    /\ charged' = [charged EXCEPT ![p] = TRUE]
    /\ pc' = [pc EXCEPT ![p] = "save"]
    /\ UNCHANGED <<mutexOwner, intervalHit, saved>>

PayFails(p) ==
    /\ pc[p] = "pay"
    /\ (~PlaceOrderWithLock \/ mutexOwner = {p})
    /\ charged' = [charged EXCEPT ![p] = FALSE]
    /\ pc' = [pc EXCEPT ![p] = "done"]
    /\ mutexOwner' = IF PlaceOrderWithLock THEN {} ELSE mutexOwner
    /\ UNCHANGED <<intervalHit, saved>>

SaveOrder(p) ==
    /\ pc[p] = "save"
    /\ charged[p]
    /\ (~PlaceOrderWithLock \/ mutexOwner = {p})
    /\ saved' = [saved EXCEPT ![p] = TRUE]
    /\ intervalHit' = IF PlaceOrderWithLock THEN TRUE ELSE intervalHit
    /\ pc' = [pc EXCEPT ![p] = "done"]
    /\ mutexOwner' = IF PlaceOrderWithLock THEN {} ELSE mutexOwner
    /\ UNCHANGED charged

Done ==
    /\ \A p \in Procs : pc[p] = "done"
    /\ UNCHANGED vars

Next ==
    \/ Done
    \/ \E p \in Procs :
         Start(p) \/ Acquire(p) \/ CheckCache(p)
           \/ PaySucceeds(p) \/ PayFails(p) \/ SaveOrder(p)

Spec == Init /\ [][Next]_vars

\* A failed ProcessPaymentResult never reaches SaveOrderDetailsAsync.
NoOrderAfterFailedPayment ==
    \A p \in Procs : saved[p] => charged[p]

\* With PlaceOrderWithLock, the mutex plus OrderWithLockCacheKey allow at most
\* one saved order before the placement interval expires (not modelled).
AtMostOneSavedOrderInInterval ==
    Cardinality({p \in Procs : saved[p]}) <= 1
====
