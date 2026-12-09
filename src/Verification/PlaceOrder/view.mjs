export const title = "Place order (two overlapping submits)";

export const state = (v) => {
  const savedCount = ["p1", "p2"].filter((p) => v.saved[p]).length;
  const chargedCount = ["p1", "p2"].filter((p) => v.charged[p]).length;
  const paying = ["p1", "p2"].some((p) => v.pc[p] === "pay" || v.pc[p] === "save");
  if (savedCount >= 2) return "Two orders saved";
  if (savedCount === 1) return "One order saved";
  if (chargedCount > savedCount) return "Charged, order not saved";
  if (paying) return "Payment in flight";
  return "No order yet";
};

export const step = (action) => {
  if (action.startsWith("Start")) return "customer submits the order";
  if (action.startsWith("Acquire")) return "placement lock is taken";
  if (action.startsWith("CheckCache")) return "placement interval is checked";
  if (action.startsWith("PaySucceeds")) return "payment succeeds";
  if (action.startsWith("PayFails")) return "payment fails";
  if (action.startsWith("SaveOrder")) return "order is stored";
  if (action === "Done") return null;
  return action;
};

export const group = (v) => {
  const savedCount = ["p1", "p2"].filter((p) => v.saved[p]).length;
  if (savedCount >= 2) return "duplicate";
  if (savedCount === 1) return "placed";
  return "open";
};

export const colors = {
  open: "blue",
  placed: "teal",
  duplicate: "orange",
};
