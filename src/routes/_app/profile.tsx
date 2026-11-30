import { createFileRoute, Link, useNavigate, useRouter } from "@tanstack/react-router";
import { useState, useEffect } from "react";
import { KeyRound, LogOut, Building2, Server, Phone, Mail, Sparkles, ChevronRight } from "lucide-react";
import { useAuth } from "@/lib/auth-context";
import { getApiUrl } from "@/lib/api-config";
import { toast } from "sonner";
import { ServerSettingsModal } from "@/components/ServerSettingsModal";

export const Route = createFileRoute("/_app/profile")({
  head: () => ({ meta: [{ title: "Profile — PO Portal" }] }),
  component: Profile,
});

function Profile() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const router = useRouter();
  const [showPwd, setShowPwd] = useState(false);
  const [showServerSettings, setShowServerSettings] = useState(false);
  const [currentPwd, setCurrentPwd] = useState("");
  const [newPwd, setNewPwd] = useState("");
  const [confirmPwd, setConfirmPwd] = useState("");
  const [pwdSaving, setPwdSaving] = useState(false);

  useEffect(() => {
    window.scrollTo({ top: 0, behavior: "instant" });
    document.documentElement.scrollTop = 0;
    document.body.scrollTop = 0;
  }, []);

  useEffect(() => {
    void router.preloadRoute({ to: "/assistant" });
  }, [router]);

  const initials = (user?.name ?? "U").split(" ").map((s) => s[0]).slice(0, 2).join("");

  return (
    <div className="mx-auto max-w-2xl space-y-5">
      <h1 className="text-2xl font-semibold tracking-tight md:text-3xl">Profile</h1>

      <div className="card-3d rounded-2xl p-6">
        <div className="flex items-center gap-4">
          <div className="flex h-16 w-16 items-center justify-center rounded-2xl bg-primary text-xl font-semibold text-primary-foreground btn-3d">
            {initials}
          </div>
          <div className="min-w-0">
            <div className="text-lg font-semibold">{user?.name}</div>
            <div className="text-sm text-muted-foreground">{user?.designation}</div>
            <div className="mt-1 inline-flex items-center gap-1.5 rounded-full bg-primary/10 px-2 py-0.5 text-xs font-medium text-primary">
              {user?.role}
            </div>
          </div>
        </div>

        <dl className="mt-6 divide-y divide-border border-t border-border">
          <Row icon={Building2} label="Department" value={user?.department ?? "—"} />
        </dl>
      </div>

      <div className="card-3d rounded-2xl p-6">
        <h2 className="text-sm font-semibold">Tools</h2>
        <div className="mt-4 space-y-2">
          <Link
            to="/assistant"
            preload="intent"
            className="flex w-full items-center justify-between rounded-lg border border-primary/20 bg-gradient-to-r from-primary/5 to-accent/10 p-3 text-left hover:border-primary/30 hover:from-primary/10"
          >
            <div className="flex items-center gap-3">
              <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-primary/10 text-primary">
                <Sparkles className="h-5 w-5" />
              </div>
              <div>
                <div className="flex items-center gap-2">
                  <span className="text-sm font-medium">Data Assistant</span>
                  <span className="rounded-full bg-primary/10 px-1.5 py-0.5 text-[10px] font-medium text-primary">
                    Beta
                  </span>
                </div>
                <p className="text-xs text-muted-foreground">
                  Ask questions about POs, stock, ledgers, production…
                </p>
              </div>
            </div>
            <ChevronRight className="h-4 w-4 shrink-0 text-muted-foreground" />
          </Link>
        </div>
      </div>

      <div className="card-3d rounded-2xl p-6">
        <h2 className="text-sm font-semibold">Admin Contact</h2>
        <p className="mt-1 text-sm text-muted-foreground">
          For queries or support, contact the admin using the details below.
        </p>
        <div className="mt-4 space-y-2">
          <a
            href="tel:+916357419694"
            className="flex w-full items-center justify-between rounded-lg border border-border bg-surface p-3 text-left hover:bg-secondary"
          >
            <div className="flex min-w-0 items-center gap-3">
              <Phone className="h-5 w-5 shrink-0 text-muted-foreground" />
              <div className="min-w-0">
                <span className="text-sm font-medium">Phone</span>
                <p className="text-xs text-muted-foreground sm:text-sm">+91 63574 19694</p>
              </div>
            </div>
          </a>
          <a
            href="mailto:gdmit@hpbl.in"
            className="flex w-full items-center justify-between rounded-lg border border-border bg-surface p-3 text-left hover:bg-secondary"
          >
            <div className="flex min-w-0 items-center gap-3">
              <Mail className="h-5 w-5 shrink-0 text-muted-foreground" />
              <div className="min-w-0">
                <span className="text-sm font-medium">Email</span>
                <p className="truncate text-xs text-muted-foreground sm:text-sm">gdmit@hpbl.in</p>
              </div>
            </div>
          </a>
        </div>
      </div>

      <div className="card-3d rounded-2xl p-6">
        <h2 className="text-sm font-semibold">Account Actions</h2>
        <div className="mt-4 space-y-2">
          <button
            onClick={() => {
              setCurrentPwd("");
              setNewPwd("");
              setConfirmPwd("");
              setShowPwd(true);
            }}
            className="flex w-full cursor-pointer items-center justify-between rounded-lg border border-border bg-surface p-3 text-left hover:bg-secondary"
          >
            <div className="flex items-center gap-3">
              <KeyRound className="h-5 w-5 text-muted-foreground" />
              <span className="text-sm font-medium">Change Password</span>
            </div>
          </button>
          <button
            onClick={() => setShowServerSettings(true)}
            className="flex w-full cursor-pointer items-center justify-between rounded-lg border border-border bg-surface p-3 text-left hover:bg-secondary"
          >
            <div className="flex items-center gap-3">
              <Server className="h-5 w-5 text-muted-foreground" />
              <span className="text-sm font-medium">Server Settings</span>
            </div>
          </button>
          <button
            onClick={() => {
              logout();
              navigate({ to: "/" });
              toast.success("Signed out");
            }}
            className="flex w-full items-center justify-between rounded-lg border border-destructive/20 bg-destructive/5 p-3 text-left hover:bg-destructive/10"
          >
            <div className="flex items-center gap-3">
              <LogOut className="h-5 w-5 text-destructive" />
              <span className="text-sm font-medium text-destructive">Logout</span>
            </div>
          </button>
        </div>
      </div>

      {showPwd && (
        <div
          className="fixed inset-0 z-50 flex items-end justify-center bg-black/50 p-4 sm:items-center"
          onClick={() => {
            if (pwdSaving) return;
            setShowPwd(false);
          }}
        >
          <div className="w-full max-w-sm rounded-xl bg-card p-5 shadow-xl" onClick={(e) => e.stopPropagation()}>
            <h3 className="text-base font-semibold">Change Password</h3>
            <p className="mt-1 text-sm text-muted-foreground">
              Use your password only — do not add the trailing ERP rights letter (p/s/a/…).
            </p>
            <div className="mt-4 space-y-3">
              <input
                type="password"
                autoComplete="current-password"
                placeholder="Current password"
                value={currentPwd}
                onChange={(e) => setCurrentPwd(e.target.value)}
                className="h-10 w-full rounded-md border border-input bg-surface px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20"
              />
              <input
                type="password"
                autoComplete="new-password"
                placeholder="New password"
                value={newPwd}
                onChange={(e) => setNewPwd(e.target.value)}
                className="h-10 w-full rounded-md border border-input bg-surface px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20"
              />
              <input
                type="password"
                autoComplete="new-password"
                placeholder="Confirm new password"
                value={confirmPwd}
                onChange={(e) => setConfirmPwd(e.target.value)}
                className="h-10 w-full rounded-md border border-input bg-surface px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20"
              />
            </div>
            <div className="mt-5 flex gap-2">
              <button
                type="button"
                disabled={pwdSaving}
                onClick={() => setShowPwd(false)}
                className="h-10 flex-1 rounded-md border border-input bg-surface text-sm font-medium hover:bg-secondary disabled:opacity-60"
              >
                Cancel
              </button>
              <button
                type="button"
                disabled={pwdSaving}
                onClick={async () => {
                  if (!user?.username) {
                    toast.error("Not signed in");
                    return;
                  }
                  if (!currentPwd || !newPwd) {
                    toast.error("Enter current and new password");
                    return;
                  }
                  if (newPwd !== confirmPwd) {
                    toast.error("New passwords do not match");
                    return;
                  }
                  setPwdSaving(true);
                  try {
                    const response = await fetch(getApiUrl("/api/Auth/change-password"), {
                      method: "POST",
                      headers: { "Content-Type": "application/json" },
                      body: JSON.stringify({
                        userName: user.username,
                        currentPassword: currentPwd,
                        newPassword: newPwd,
                      }),
                    });
                    const data = await response.json().catch(() => ({}));
                    if (!response.ok) {
                      throw new Error(
                        typeof data?.message === "string" && data.message.trim()
                          ? data.message
                          : "Could not update password",
                      );
                    }
                    setShowPwd(false);
                    setCurrentPwd("");
                    setNewPwd("");
                    setConfirmPwd("");
                    toast.success("Password updated");
                  } catch (err) {
                    toast.error(err instanceof Error ? err.message : "Could not update password");
                  } finally {
                    setPwdSaving(false);
                  }
                }}
                className="h-10 flex-1 rounded-md bg-primary text-sm font-semibold text-primary-foreground hover:bg-primary/90 disabled:opacity-60"
              >
                {pwdSaving ? "Updating…" : "Update"}
              </button>
            </div>
          </div>
        </div>
      )}

      <ServerSettingsModal isOpen={showServerSettings} onClose={() => setShowServerSettings(false)} />
    </div>
  );
}

function Row({ icon: Icon, label, value }: { icon: React.ComponentType<{ className?: string }>; label: string; value: string }) {
  return (
    <div className="flex items-center justify-between gap-3 py-3">
      <div className="flex items-center gap-3">
        <Icon className="h-4 w-4 text-muted-foreground" />
        <span className="text-sm text-muted-foreground">{label}</span>
      </div>
      <span className="text-sm font-medium">{value}</span>
    </div>
  );
}
