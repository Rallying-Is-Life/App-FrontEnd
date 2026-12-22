# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: tests/drawer-interaction.test.ts >> Drawer Interaction Tests >> focus trap works when drawer is open
- Location: tests/drawer-interaction.test.ts:22:5

# Error details

```
Test timeout of 30000ms exceeded.
```

# Page snapshot

```yaml
- generic [active] [ref=e1]:
  - link "Skip to main content" [ref=e2] [cursor=pointer]:
    - /url: "#main-content"
  - banner [ref=e3]:
    - navigation [ref=e4]:
      - generic [ref=e5]:
        - link "Love Rallying" [ref=e6] [cursor=pointer]:
          - /url: ""
        - generic [ref=e7]:
          - list [ref=e8]:
            - listitem [ref=e9]:
              - link "Home" [ref=e10] [cursor=pointer]:
                - /url: ""
            - listitem [ref=e11]:
              - link "Can You Help" [ref=e12] [cursor=pointer]:
                - /url: CanHelp
            - listitem [ref=e13]:
              - link "Statistics" [ref=e14] [cursor=pointer]:
                - /url: Statistics
            - listitem [ref=e15]:
              - button "Directories" [ref=e16] [cursor=pointer]
            - listitem [ref=e17]:
              - link "Privacy" [ref=e18] [cursor=pointer]:
                - /url: Privacy
            - listitem [ref=e19]:
              - link "About" [ref=e20] [cursor=pointer]:
                - /url: About
          - list [ref=e21]:
            - listitem [ref=e22]:
              - link "Sign in" [ref=e23] [cursor=pointer]:
                - /url: login
  - generic [ref=e24]:
    - complementary [ref=e25]:
      - navigation [ref=e27]:
        - list [ref=e28]:
          - listitem [ref=e29]:
            - link "Home" [ref=e30] [cursor=pointer]:
              - /url: ""
          - listitem [ref=e31]:
            - link "Can You Help" [ref=e32] [cursor=pointer]:
              - /url: CanHelp
          - listitem [ref=e33]:
            - link "Statistics" [ref=e34] [cursor=pointer]:
              - /url: Statistics
          - listitem [ref=e35]:
            - link "Cars" [ref=e36] [cursor=pointer]:
              - /url: Cars
          - listitem [ref=e37]:
            - link "Clubs" [ref=e38] [cursor=pointer]:
              - /url: Clubs
          - listitem [ref=e39]:
            - link "Drivers" [ref=e40] [cursor=pointer]:
              - /url: Drivers
          - listitem [ref=e41]:
            - link "Co-Drivers" [ref=e42] [cursor=pointer]:
              - /url: CoDrivers
          - listitem [ref=e43]:
            - link "Rallies" [ref=e44] [cursor=pointer]:
              - /url: Rallies
          - listitem [ref=e45]:
            - link "Recovery Units" [ref=e46] [cursor=pointer]:
              - /url: RecoveryUnits
          - listitem [ref=e47]:
            - link "Rescue Units" [ref=e48] [cursor=pointer]:
              - /url: RescueUnits
          - listitem [ref=e49]:
            - link "Privacy" [ref=e50] [cursor=pointer]:
              - /url: Privacy
          - listitem [ref=e51]:
            - link "About" [ref=e52] [cursor=pointer]:
              - /url: About
          - text: "}"
    - navigation "breadcrumb":
      - list
    - main [ref=e53]:
      - generic [ref=e54]:
        - heading "Love Rallying" [level=1] [ref=e55]
        - paragraph [ref=e56]: Love Rallying — a new, free platform for rally results (with live results to come), driver and car profiles, club profiles and all things rallying. Built on crowd-sourced data, the stats and information will grow immense. And best of all — no adverts.
        - generic [ref=e57]:
          - link [ref=e59] [cursor=pointer]:
            - /url: Clubs
            - generic [ref=e61]:
              - text: 🏁
              - heading "Clubs" [level=5] [ref=e62]
              - paragraph
          - link [ref=e64] [cursor=pointer]:
            - /url: Rallies
            - generic [ref=e66]:
              - text: 🏆
              - heading "Rallies" [level=5] [ref=e67]
              - paragraph
        - generic [ref=e68]:
          - link [ref=e70] [cursor=pointer]:
            - /url: Cars
            - generic [ref=e72]:
              - text: 🚗
              - heading "Cars" [level=5] [ref=e73]
              - paragraph
          - link [ref=e75] [cursor=pointer]:
            - /url: Drivers
            - generic [ref=e77]:
              - text: 👤
              - heading "Drivers" [level=5] [ref=e78]
              - paragraph
          - link [ref=e80] [cursor=pointer]:
            - /url: CoDrivers
            - generic [ref=e82]:
              - text: 👥
              - heading "Co-Drivers" [level=5] [ref=e83]
              - paragraph
        - generic [ref=e84]:
          - link [ref=e86] [cursor=pointer]:
            - /url: RescueUnits
            - generic [ref=e88]:
              - text: 🚑
              - heading "Rescue Units" [level=5] [ref=e89]
              - paragraph
          - link [ref=e91] [cursor=pointer]:
            - /url: RecoveryUnits
            - generic [ref=e93]:
              - text: 🔧
              - heading "Recovery Units" [level=5] [ref=e94]
              - paragraph
  - contentinfo [ref=e95]:
    - generic [ref=e96]:
      - list [ref=e97]:
        - listitem [ref=e98]:
          - link "Privacy" [ref=e99] [cursor=pointer]:
            - /url: Privacy
        - listitem [ref=e100]:
          - link "GitHub" [ref=e101] [cursor=pointer]:
            - /url: https://github.com/Rallying-Is-Life/
      - generic [ref=e102]: © 2026 - Love Rallying
  - region "Notifications"
```