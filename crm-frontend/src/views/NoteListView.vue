<template>
  <div class="note-page">
    <div class="page-header">
      <h2 class="page-title">Notes</h2>

      <button
        v-if="isAdmin || isSalesRep"
        class="btn btn-primary"
        @click="$router.push('/createnote')"
      >
        + Create Note
      </button>
    </div>

    <div>
      <div v-if="notes.length === 0">
        <h5>No Notes Found</h5>
      </div>
      <div v-else class="table-wrapper">
        <table class="note-table">
          <thead>
            <tr>
              <th>Content</th>

              <th>CreatedDate</th>
              <th>ReminderDate</th>
              <th>CustomerName</th>
              <th>Reminder Status</th>
              <th>CustomerStatus</th>
              <th>Actions</th>
            </tr>
          </thead>

          <tbody>
            <tr v-for="note in notes" :key="note.id">
              <td>{{ note.content }}</td>

              <td>{{ formatDate(note.createdDate) }}</td>
              <td>
                {{ note.reminderDate ? formatDate(note.reminderDate) : "-" }}
              </td>

              <td>{{ note.customerName }}</td>
              <td>
                <span
                  :class="
                    note.isReminderCompleted
                      ? 'reminder-completed'
                      : 'reminder-pending'
                  "
                >
                  {{ note.isReminderCompleted ? "Completed" : "Pending" }}
                </span>
              </td>
              <td>
                <span
                  :class="{
                    'status-active': note.customerStatus === 'Active',
                    'status-inactive': note.customerStatus === 'Inactive',
                  }"
                >
                  {{ note.customerStatus }}
                </span>
              </td>
              <td class="action-buttons">
                <button
                  class="icon-btn view"
                  @click="viewNote(note.id)"
                  title="View Note"
                >
                  <i class="bi bi-eye"></i>
                </button>

                <!-- EDIT BUTTON -->
                <button
                  v-if="isAdmin || isSalesRep"
                  class="icon-btn edit"
                  @click="handleEdit(note)"
                  :title="
                    note.customerStatus === 'Inactive'
                      ? 'Cannot edit note for inactive customer'
                      : 'Edit Note'
                  "
                  :class="{ inactive: note.customerStatus === 'Inactive' }"
                >
                  <i class="bi bi-pencil"></i>
                </button>

                <!-- DELETE BUTTON (Admin only) -->
                <button
                  v-if="isAdmin"
                  class="icon-btn delete"
                  @click="openDeleteModal(note)"
                  title="Delete Note"
                >
                  <i class="bi bi-trash"></i>
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      <div v-if="showDeleteModal" class="modal-overlay">
      <div class="delete-modal">
        <h5><i class="bi bi-trash icon-btn delete"></i> Delete Note</h5>

        <p>
          Are you sure you want to delete
          <strong>{{ noteToDelete.content}}</strong
          >?
        </p>

        <div class="warning-box">
          <p>This action cannot be undone.</p>
          <p class="future-note">
          Notes and related data will also be removed.
          </p>
        </div>

        <div class="modal-actions">
          <button class="btn btn-secondary" @click="showDeleteModal = false">
            Cancel
          </button>

          <button class="btn btn-primary" @click="deleteNote">
            Delete
          </button>
        </div>
      </div>
    </div>
    </div>
  </div>
</template>
<script>
import api from "@/services/api";

export default {
  name: "NoteListView",
  data() {
    return {
      notes: [],
      showDeleteModal:false,
      noteToDelete:null,

    };
  },
  mounted() {
    this.fetchNotes();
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
    viewNote(id) {
      this.$router.push(`/notedetails/${id}`);
    },
    updateNote(id) {
      this.$router.push(`/updatenote/${id}`);
    },
    

    async fetchNotes() {
      try {
       

        const response = await api.get("/note", );

        this.notes = response.data;
      } catch (err) {
        if (err.response) {
          const status = err.response.status;
          const message = err.response.data?.message;

          if (status === 403) {
            this.$toast.error(message || "You are not allowed !");
          } else if (status === 401) {
            this.$toast.error("Sesson expired Please login again!");
            this.$router.push("/login");
          } else {
           this.$toast.error("An unexpected error occcured!");
          }
        } else {
          this.$toast.error("Server is unreachable!");
        }
      }
    },

    formatDate(date) {
      if (!date) return "-";
      return new Date(date).toLocaleDateString();
    },
    handleEdit(note) {
      if (note.customerStatus === "Inactive") {
        this.$toast.info("Cannot edit note for inactive customer");
        return;
      }
      this.updateNote(note.id);
    },
    openDeleteModal(note) {
      this.noteToDelete = note;
      this.showDeleteModal = true;
  },
  async deleteNote() {
      const id=this.noteToDelete.id
      try {
        await api.delete(`/note/${id}`);

        this.$toast.success("Note deleted successfully");

        // Close modal and reset
        this.showDeleteModal = false;
        this.noteToDelete = null;

        // Refresh the customer list
        this.fetchNotes();
      } catch (err) {
        if (!err.response) {
          this.$toast.error("Server is unreachable!");
          return;
        }

        const status = err.response.status;
        const message = err.response.data?.message;

        if (status === 404) {
          this.$toast.error(message || "Customer Not Found !");
          this.$router.push("/customerlist");
        } else if (status === 403) {
          this.$toast.error(message || "You are not allowed !");
          this.$router.push("/customerlist");
        } else if (status === 401) {
          this.$toast.error("Sesson expired Please login again!");
          this.$router.push("/login");
        } else {
          this.$toast.error("An unexpected error occcured!");
        }
      }
    },
}};
</script>
<style scoped lang="scss">
@use "../assets/scss/variable" as var;
.note-page {
  padding: 20px;
  background: linear-gradient(180deg, #eef2f7 0%, #f8fafc 100%);
}
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.page-title {
  margin-bottom: 20px;
}

.create-btn {
  background-color: #1976d2;
  color: white;
  padding: 8px 16px;
}
.view {
  background-color: #4caf50;
}

.edit {
  background-color: #ff9800;
}

.delete {
  background-color: #f44336;
}
.table-wrapper {
  background: white;
  padding: 15px;
  border-radius: 8px;
  overflow-x: auto;
}

/* TABLE */
.note-table {
  width: 100%;
  border-collapse: collapse;
  min-width: 900px;
}

/* HEADER */
.note-table th {
  background-color: #f4f6f8;
  padding: 10px;
  text-align: left;
}

/* CELLS */
.note-table td {
  padding: 10px;
  border-top: 1px solid #eee;
}

/* ROW HOVER */
.note-table tr:hover {
  background-color: #f9f9f9;
}


.note-table tr:hover {
  background: #f3f4f6; /* slightly darker than default row background */
  transition: background 0.2s ease;
}
.note-table td {
  padding: 8px 10px; /* slightly smaller for neatness */
  vertical-align: middle; /* aligns all cell content vertically */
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
.action-buttons {
  display: flex;
  gap: 8px;
}

/* ICON BUTTON */
.icon-btn {
  border: none;
  width: 34px;
  height: 34px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 6px;
  cursor: pointer;
  font-size: 15px;
  transition: background 0.2s;
}

/* VIEW */
.icon-btn.view {
  background: #e8f5e9;
  color: #2e7d32;
}

.icon-btn.view:hover {
  background: #c8e6c9;
}

/* EDIT */
.icon-btn.edit {
  background: #fff3e0;
  color: #ef6c00;
}

.icon-btn.edit:hover {
  background: #ffe0b2;
}

/* DELETE */
.icon-btn.delete {
  background: #ffebee;
  color: #c62828;
}

.icon-btn.delete:hover {
  background: #ffcdd2;
}
.icon-btn.disabled {
  opacity: 0.5;
  cursor: not-allowed;
  pointer-events: none;
}
.disabled-btn {
  opacity: 0.5;
  cursor: not-allowed;
  pointer-events: none; /* prevents clicks */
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
.icon-btn.edit.inactive {
  opacity: 0.6; /* subtle hint it's not active */
  cursor: not-allowed;
}
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: rgba(0, 0, 0, 0.35); /* semi-transparent dark */
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 2000; /* on top of everything */
}

/* MODAL CARD */
.delete-modal {
  background: #fff;
  padding: 2rem;
  width: 420px;
  max-width: 90%; /* responsive for mobile */
  border-radius: 12px;
  border: 1px solid #e5e7eb;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.15);
  position: relative;
  text-align: left;
  font-family: var.$font-family-base;
}

/* MODAL TITLE */
.delete-modal h5 {
  font-size: 1.25rem;
  font-weight: 600;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  margin-bottom: 1rem;
}

/* WARNING BOX */
.warning-box {
  background: #fff5f5;
  border: 1px solid #fecaca;
  padding: 12px;
  border-radius: 6px;
  margin: 15px 0;
  font-size: 0.9rem;
  color: #b91c1c;
}

/* FUTURE NOTE */
.future-note {
  color: #6b7280;
  font-size: 0.85rem;
  margin-top: 4px;
}

/* MODAL ACTION BUTTONS */
.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}
</style>
