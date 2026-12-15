import type { ProductConfig } from './product';
export const product: ProductConfig = {
  "name": "MAVIO Connect",
  "tagline": "Stronger connections. Smarter business.",
  "summary": "Manage customer relationships, follow-ups and opportunities in one sales workspace.",
  "chart": "Opportunities by stage",
  "chartsPage": "pipeline",
  "pages": [
    {
      "id": "customers",
      "label": "Customers",
      "icon": "◇",
      "table": "customers",
      "columns": [
        "name",
        "segment"
      ],
      "forms": [
        {
          "action": "customer",
          "label": "Save customer",
          "fields": [
            {
              "key": "name",
              "label": "Customer name",
              "type": "text"
            },
            {
              "key": "segment",
              "label": "Segment",
              "type": "text"
            }
          ],
          "editable": true
        },
        {
          "action": "import",
          "label": "Import customers",
          "fields": [
            {
              "key": "csv",
              "label": "Customer CSV",
              "type": "textarea",
              "hint": "Use a Name,Segment header and up to 100 rows."
            }
          ]
        }
      ]
    },
    {
      "id": "contacts",
      "label": "Contacts",
      "icon": "◎",
      "table": "contacts",
      "columns": [
        "name",
        "company",
        "email"
      ],
      "forms": [
        {
          "action": "contact",
          "label": "Save contact",
          "fields": [
            {
              "key": "customer",
              "label": "Customer",
              "type": "select",
              "source": "customer"
            },
            {
              "key": "name",
              "label": "Contact name",
              "type": "text"
            },
            {
              "key": "email",
              "label": "Email",
              "type": "email"
            }
          ],
          "editable": true
        }
      ]
    },
    {
      "id": "leads",
      "label": "Leads",
      "icon": "◉",
      "table": "leads",
      "columns": [
        "name",
        "company",
        "source",
        "status"
      ],
      "forms": [
        {
          "action": "lead",
          "label": "Save lead",
          "fields": [
            {
              "key": "name",
              "label": "Lead name",
              "type": "text"
            },
            {
              "key": "company",
              "label": "Company",
              "type": "text"
            },
            {
              "key": "source",
              "label": "Lead source",
              "type": "text"
            },
            {
              "key": "status",
              "label": "Lead status",
              "type": "select",
              "values": [
                "New",
                "Contacted",
                "Qualified",
                "Closed"
              ]
            }
          ],
          "editable": true
        }
      ]
    },
    {
      "id": "pipeline",
      "label": "Sales pipeline",
      "icon": "▦",
      "table": "opportunities",
      "columns": [
        "name",
        "company",
        "value",
        "stage",
        "closeDate"
      ],
      "forms": [
        {
          "action": "opportunity",
          "label": "Save opportunity",
          "fields": [
            {
              "key": "customer",
              "label": "Customer",
              "type": "select",
              "source": "customer"
            },
            {
              "key": "name",
              "label": "Opportunity name",
              "type": "text"
            },
            {
              "key": "value",
              "label": "Value (USD)",
              "type": "number"
            },
            {
              "key": "stage",
              "label": "Stage",
              "type": "select",
              "source": "stage"
            },
            {
              "key": "closeDate",
              "label": "Expected close date",
              "type": "date"
            }
          ],
          "editable": true
        }
      ],
      "kanban": true
    },
    {
      "id": "tasks",
      "label": "Tasks & follow-ups",
      "icon": "✓",
      "table": "tasks",
      "columns": [
        "title",
        "company",
        "type",
        "due",
        "status"
      ],
      "forms": [
        {
          "action": "task",
          "label": "Schedule task",
          "fields": [
            {
              "key": "customer",
              "label": "Customer",
              "type": "select",
              "source": "customer"
            },
            {
              "key": "title",
              "label": "Task title",
              "type": "text"
            },
            {
              "key": "due",
              "label": "Due date",
              "type": "date"
            },
            {
              "key": "type",
              "label": "Type",
              "type": "select",
              "values": [
                "Follow-up",
                "Task"
              ]
            }
          ],
          "editable": true
        }
      ],
      "task": true
    },
    {
      "id": "interactions",
      "label": "Interactions",
      "icon": "◷",
      "table": "interactions",
      "columns": [
        "when",
        "company",
        "channel",
        "note"
      ],
      "forms": [
        {
          "action": "interaction",
          "label": "Log interaction",
          "fields": [
            {
              "key": "customer",
              "label": "Customer",
              "type": "select",
              "source": "customer"
            },
            {
              "key": "channel",
              "label": "Channel",
              "type": "select",
              "values": [
                "Call",
                "Email",
                "Meeting",
                "Note"
              ]
            },
            {
              "key": "note",
              "label": "Interaction notes",
              "type": "textarea"
            }
          ]
        }
      ]
    },
    {
      "id": "reports",
      "label": "Sales reports",
      "icon": "▥",
      "table": "opportunities",
      "columns": [
        "name",
        "company",
        "stage",
        "value",
        "weighted",
        "closeDate"
      ],
      "forms": [],
      "export": true
    },
    {
      "id": "timeline",
      "label": "Activity timeline",
      "icon": "≡",
      "table": "audit",
      "columns": [
        "when",
        "action",
        "details"
      ],
      "forms": []
    }
  ],
  "accent": "teal"
};
