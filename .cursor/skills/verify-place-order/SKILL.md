---
name: verify-place-order
description: Formally check PlaceOrderAsync against double-submit and failed-payment invariants. Use when changing order placement, payment processing, PlaceOrderWithLock, or the order-placement interval cache.
---

# Verify place order

A failed payment must not create an order. Two overlapping `PlaceOrderAsync` calls for one customer must not create two orders while `PlaceOrderWithLock` is on.

Harm if this breaks: the store charges a card, or writes two orders, for one checkout click.

## When to run

Run this check when a change touches any of:

- `src/Libraries/Nop.Services/Orders/OrderProcessingService.cs` (`PlaceOrderAsync`, `GetProcessPaymentResultAsync`, `SaveOrderDetailsAsync`)
- `src/Libraries/Nop.Core/Domain/Orders/OrderSettings.cs` (`PlaceOrderWithLock`, `MinimumOrderPlacementInterval`)
- `src/Libraries/Nop.Services/Payments/ProcessPaymentRequest.cs` (`OrderGuid`)

If those files changed after the sync commit below, treat the model as stale until you confirm it still matches the code.

## What is verified

Model: `src/Verification/PlaceOrder/PlaceOrder.tla`

Two callers (`p1`, `p2`), one customer. Each caller is one `PlaceOrderAsync`. Payment success or failure is a single step matching `GetProcessPaymentResultAsync`. Saving is a single step matching `SaveOrderDetailsAsync` after `processPaymentResult.Success`. The named `Mutex` and `OrderWithLockCacheKey` are modelled only when `PlaceOrderWithLock` is TRUE.

Rules:

- `NoOrderAfterFailedPayment`: `saved[p]` only if that call charged. Maps to the `if (processPaymentResult.Success)` guard before `SaveOrderDetailsAsync`.
- `AtMostOneSavedOrderInInterval`: at most one saved order. This is the lock plus cache. It is required in `PlaceOrderLocked.cfg`. It is also listed in `PlaceOrderDefault.cfg` so a run of the default setting will show the double-submit path.

## Bounds and assumptions

- Two overlapping calls, one customer, one placement interval. The interval never expires.
- Recurring carts, notifications, cart-to-order-item moves, and gift cards are omitted.
- An exception after a successful charge and before `SaveOrderDetailsAsync` is omitted. The C# `try` around both calls can leave a charge without an order; this model does not check that.
- `OrderGuid` uniqueness in the database is omitted.
- A pass is a pass of this model at these bounds, not of checkout as a whole.

## How to run

Do not copy a TLC command from memory. Read every result with `/statechart`. Point it at the spec and the config you mean:

- Locked path (the safety the mutex is for): `src/Verification/PlaceOrder/PlaceOrder.tla` with `src/Verification/PlaceOrder/PlaceOrderLocked.cfg` and `src/Verification/PlaceOrder/view.mjs`.
- Default install (`PlaceOrderWithLock = false` in `InstallRequiredData`): the same spec with `src/Verification/PlaceOrder/PlaceOrderDefault.cfg`.

Expect `PlaceOrderLocked.cfg` to keep both rules. Expect `PlaceOrderDefault.cfg` to break `AtMostOneSavedOrderInInterval` (two callers both take `PaySucceeds` then `SaveOrder`).

If a rule breaks, `/statechart` gives the shortest path in plain words. A counterexample in the locked config is a bug in the model or in `PlaceOrderAsync`. Do not weaken the invariant to make TLC green.

If the code change is intended (for example a new lock), update the TLA so each action still matches one indivisible step in the C#, then re-run. Move **Sync commit** forward only after that confirmation.

## Tell a modeling error from a product bug

- Modeling error: TLC path uses a step the C# cannot take (for example `SaveOrder` while `charged[p]` is FALSE, but the C# still has the Success guard). Fix the TLA.
- Product bug: TLC path is a sequence `PlaceOrderAsync` can take, stated in method names. Report it. Do not edit product code unless asked. Do not weaken the rule.

## Catch a break (sanity)

A check that has never failed proves nothing. To confirm the locked config still sees a removed Success guard, temporarily let `SaveOrder` fire from `pay` without `charged[p]`, run `/statechart` on `PlaceOrderLocked.cfg`, and expect `NoOrderAfterFailedPayment` to break. Drop that scratch edit before you leave the files.

## Coverage

| Check | Code |
|---|---|
| `Start` / `PaySucceeds` / `PayFails` / `SaveOrder` | `OrderProcessingService.PlaceOrderAsync` |
| `PaySucceeds` / `PayFails` | `GetProcessPaymentResultAsync` → `ProcessPaymentAsync` |
| `SaveOrder` | `SaveOrderDetailsAsync` |
| `Acquire` / `CheckCache` / `intervalHit` | `PlaceOrderWithLock` mutex and `OrderWithLockCacheKey` |

Sync commit: `78f243aa28c37ad3d9e3b62c454af8c1d7ad4d84`

After a later change to the covered methods, run `/maintain-formal-verification-skill` or re-read those methods and this model together, then move this hash only when they still match.
