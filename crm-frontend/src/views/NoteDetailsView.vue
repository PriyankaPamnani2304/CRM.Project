<template>
  <section class="page-wrapper">
    <div class="page-container">
      <h2 class="page-title">Note Details</h2>

      <div v-if="note" class="page-card">
        <!-- Note Info -->
        <div class="section">
          <h3>Note Info</h3>

          <div class="details-list">
            <div>
              <strong>Content:</strong>
              {{ note.content }}
            </div>

            <div>
              <strong>Reminder Date:</strong>
              {{ note.reminderDate ? formatDate(note.reminderDate) : "-" }}
            </div>

            <div>
              <strong>Reminder Status:</strong>
              <span
                style="margin-left: 4px"
                :class="
                  note.isReminderCompleted
                    ? 'reminder-completed'
                    : 'reminder-pending'
                "
              >
                {{ note.isReminderCompleted ? "Completed" : "Pending" }}
              </span>
            </div>

            <div>
              <strong>Created Date:</strong>
              {{ formatDate(note.createdDate) }}
            </div>
          </div>
        </div>

        <!-- Customer Info -->
        <div class="section">
          <h3>Customer Info</h3>

          <div class="details-grid">
            <div>
              <strong>Customer:</strong>

              <router-link
                :to="`/customerdetails/${note.customerId}`"
                class="customer-link"
              >
                {{ note.customerName }}
              </router-link>
            </div>

            <div>
              <strong>Status:</strong>

              <span
                style="margin-left: 4px"
                :class="{
                  'status-active': note.customerStatus === 'Active',
                  'status-inactive': note.customerStatus === 'Inactive',
                }"
              >
                {{ note.customerStatus }}
              </span>
            </div>
          </div>
        </div>

        <!-- Actions -->
        <div class="detail-actions">
          <button
            v-if="isAdmin || isSalesRep"
            class="btn btn-outline"
            @click="goToEdit(note.id)"
          >
            Edit
          </button>

          <button class="btn btn-secondary" @click="$router.back()">
            Back
          </button>
        </div>
      </div>

      <div v-else class="empty-state">Note not found or access denied.</div>
    </div>
  </section>
</template>

<script>
import axios from "axios";

export default {
  name: "NoteDetailsView",
  data() {
    return {
      note: null,
    };
  },

  mounted() {
    this.fetchNote();
  },

  computed: {
    isAdmin() {
      return this.$store.state.user?.role === "Admin";
    },
    isSalesRep() {
      return this.$store.state.user?.role === "SalesRep";
    },
  },

  methods: {
    async fetchNote() {
      try {
        const token = localStorage.getItem("token");

        const response = await axios.get(
          `https://localhost:7053/api/note/${this.$route.params.id}`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
          },
        );

        this.note = response.data;
      } catch (err) {
        if (!err.response) {
          this.$toast.error("Server is unreachable!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;

        if (status === 404) {
          this.$toast.error(message || " Not Found !");
          this.$router.push("/notelist");
        } else if (status === 403) {
           this.$toast.error(message || " You are not allowed !");
          this.$router.push("/notelist");
        } else if (status === 401) {
           this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else {
          this.$toast.error("An unexpected error occcured!");
        }
      }
    },

    formatDate(date) {
      if (!date) return "-";
      return new Date(date).toLocaleDateString();
    },
    goToEdit(id) {
      this.$router.push(`/updatenote/${id}`);
    },
  },
};
</script>
<style scoped>
.customer-link {
  color: #2563eb;
  text-decoration: none;
  font-weight: 500;
}

.customer-link:hover {
  text-decoration: underline;
}

.detail-actions {
  margin-top: 20px;
  display: flex;
  gap: 10px;
}

.details-list {
  color: #4b5563;
}

.details-list div {
  margin-bottom: 12px;
}
.status-active {
  color: #2e7d32;
  font-weight: 600;
  font-size: 0.85rem;
}
.status-inactive {
  color: #d32f2f;
  font-weight: 600;
  font-size: 0.85rem;
}
.status-active,
.status-inactive {
  display: inline-flex; /* align dot and text horizontally */
  align-items: center; /* vertically center dot with text */
  gap: 4px; /* space between dot and text */
  font-weight: 600;
  font-size: 0.85rem;
}

/* Dot before text */
.status-active::before,
.status-inactive::before {
  content: "";
  width: 6px;
  height: 6px;
  border-radius: 50%;
  display: inline-block;
}

/* Dot colors */
.status-active::before {
  background-color: #2e7d32; /* green */
}

.status-inactive::before {
  background-color: #d32f2f; /* red */
}
.reminder-completed {
  color: #1976d2; /* blue */
  font-weight: 600;
  font-size: 0.85rem;
}
.reminder-pending {
  color: #ff9800; /* orange */
  font-weight: 600;
  font-size: 0.85rem;
}
/* Reminder Status */
/* Reminder Status */
.reminder-completed,
.reminder-pending {
  display: inline-flex; /* align dot + text */
  align-items: center; /* vertically center */
  gap: 4px; /* space between dot and text */
  font-weight: 600;
  font-size: 0.85rem;
}

/* Dot before text */
.reminder-completed::before,
.reminder-pending::before {
  content: "";
  width: 6px;
  height: 6px;
  border-radius: 50%;
  display: inline-block;
}

/* Dot colors */
.reminder-completed::before {
  background-color: #1976d2; /* blue */
}

.reminder-pending::before {
  background-color: #ff9800; /* orange */
}
.details-grid div {
  display: flex;
  align-items: center;
  gap: 4px;
  margin-bottom: 12px;
}

.details-grid strong {
  font-weight: 600;
  /* remove min-width */
}
.status-active::before,
.status-inactive::before {
  vertical-align: middle; /* ensures baseline alignment */
  margin-top: 1px;        /* nudge down slightly */
}
.reminder-completed::before,
.reminder-pending::before {
  vertical-align: middle;
  margin-top: 1px;
}


</style>
